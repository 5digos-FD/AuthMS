using Application.Interfaces.IQuery;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices.IAuthServices;
using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service
{
    public class NotificationDispatcher : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationDispatcher(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }        

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Diccionario de mensajes por defecto
            var defaultMessages = new Dictionary<NotificationType, string>
            {
                { NotificationType.ReservationCreated, "Tu reserva ha sido confirmada correctamente." },
                { NotificationType.PaymentSucceeded,  "Hemos recibido tu pago con éxito." },
                { NotificationType.Reminder,          "Te recordamos que tienes una reserva próxima." },
                { NotificationType.ReservationEndingSoon, "¡Atención! Tu reserva está por vencer en breve. Extiéndela ahora para evitar cargos adicionales." },
                { NotificationType.Overdue,           "Has excedido el tiempo de tu reserva. Se aplicarán cargos adicionales." },
                { NotificationType.Custom,            "Tienes una nueva notificación de Rentify." }
            };

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                var userQuery = scope.ServiceProvider.GetRequiredService<IUserQuery>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                var pendings = await repo.GetPending();
                foreach (var n in pendings)
                {
                    try
                    {
                        // 1) Determinar cuerpo del email
                        string raw = n.Payload?.Trim('"');
                        string body;
                        if (string.IsNullOrWhiteSpace(raw) || raw.Equals("null", StringComparison.OrdinalIgnoreCase))
                        {
                            // Usa plantilla por tipo
                            body = defaultMessages.TryGetValue(n.Type, out var template)
                                ? template
                                : defaultMessages[NotificationType.Custom];
                        }
                        else
                        {
                            body = raw;
                        }

                        // 2) Obtener email y enviar
                        var user = await userQuery.GetUserById(n.UserId);
                        if (user != null)
                        {
                            await emailService.SendCustomNotification(user.Email, body);
                        }

                        // 3) Marcar como enviado
                        n.Status = NotificationStatus.Sent;
                        n.SentAt = DateTime.UtcNow;
                    }
                    catch
                    {
                        // Marcar fallo sin detener el loop
                        n.Status = NotificationStatus.Failed;
                    }

                    // 4) Guardar cambios de estado
                    await repo.Update(n);
                }

                // Espera antes de volver a chequear
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
