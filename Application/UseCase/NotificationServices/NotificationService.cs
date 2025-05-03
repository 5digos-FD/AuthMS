using Application.Dtos.Request;
using Application.Interfaces.IQuery;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Interfaces.IServices.IAuthServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.UseCase.NotificationServices
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        private readonly IUserQuery _userQuery;
        private readonly IEmailService _emailService;

        public NotificationService(
            INotificationRepository repo,
            IUserQuery userQuery,
            IEmailService emailService)
        {
            _repo = repo;
            _userQuery = userQuery;
            _emailService = emailService;
        }


        //public async Task EnqueueEvent(NotificationEventRequest request)
        //{
        //    // 1. Validar y parsear EventType
        //    if (!Enum.TryParse<NotificationType>(request.EventType, out var type))
        //        throw new InvalidOperationException($"Tipo de evento '{request.EventType}' inválido.");

        //    // 1.1. Persistir notificación en BD
        //    var notif = new Notification
        //    {
        //        NotificationId = Guid.NewGuid(),
        //        UserId = request.UserId,
        //        Type = type,
        //        Status = NotificationStatus.Pending,
        //        CreatedAt = DateTime.Now,
        //        Payload = JsonSerializer.Serialize(request.Payload)
        //    };
        //    await _repo.Add(notif);

        //    // 2. Enviar email inmediato si corresponde
        //    var user = await _userQuery.GetUserById(request.UserId);
        //    if (user == null)
        //        throw new KeyNotFoundException($"Usuario {request.UserId} no encontrado.");

        //    string email = user.Email;
        //    switch (type)
        //    {
        //        case NotificationType.ReservationCreated:
        //            // ejemplo: reenviar como mensaje genérico
        //            await _emailService.SendCustomNotification(email, request.Payload.ToString());
        //            break;
        //        case NotificationType.PaymentSucceeded:
        //            await _emailService.SendCustomNotification(email, request.Payload.ToString());
        //            break;
        //        case NotificationType.Reminder:
        //            await _emailService.SendCustomNotification(email, request.Payload.ToString());
        //            break;
        //        case NotificationType.Overdue:
        //            await _emailService.SendCustomNotification(email, request.Payload.ToString());
        //            break;
        //        case NotificationType.Custom:
        //            await _emailService.SendCustomNotification(email, request.Payload.ToString());
        //            break;
        //        default:
        //            throw new InvalidOperationException($"Tipo de notificación {type} no soportado.");
        //    }

        //    // 3. Actualizar estado a 'Sent'
        //    notif.Status = NotificationStatus.Sent;
        //    notif.SentAt = DateTime.Now;
        //    await _repo.Update(notif);
        //}

        public async Task EnqueueEvent(NotificationEventRequest request)
        {
            // 1) Parsear el tipo
            if (!Enum.TryParse<NotificationType>(request.EventType, out var type))
                throw new InvalidOperationException($"Tipo de evento '{request.EventType}' inválido.");

            // 2) Persistir notificación
            var notif = new Notification
            {
                NotificationId = Guid.NewGuid(),
                UserId = request.UserId,
                Type = type,
                Status = NotificationStatus.Pending,
                CreatedAt = DateTime.Now,
                Payload = JsonSerializer.Serialize(request.Payload)
            };
            await _repo.Add(notif);

            // 3) Definir plantillas por defecto
            var defaultMessages = new Dictionary<NotificationType, string>
            {
                { NotificationType.ReservationCreated, "Tu reserva ha sido confirmada correctamente." },
                { NotificationType.PaymentSucceeded,  "Hemos recibido tu pago con éxito." },
                { NotificationType.Reminder,          "Te recordamos que tu reserva esta próxima a vencer. Extiéndela para evitar cargos adicionales" },
                { NotificationType.Overdue,           "Has excedido el tiempo de tu reserva. Se aplicarán cargos adicionales." },
                { NotificationType.Custom,            string.Empty }  // Si es custom y no viene payload, no enviamos nada
            };

            // 4) Determinar el mensaje a enviar
            string message;
            var payloadStr = request.Payload?.ToString();
            if (!string.IsNullOrWhiteSpace(payloadStr))
            {
                message = payloadStr;
            }
            else if (defaultMessages.TryGetValue(type, out var template) && !string.IsNullOrEmpty(template))
            {
                message = template;
            }
            else
            {
                // Si ni payload ni plantilla existe, abortar o usar un genérico
                message = "Tienes una nueva notificación de Rentify.";
            }

            // 5) Enviar email
            var user = await _userQuery.GetUserById(request.UserId)
                       ?? throw new KeyNotFoundException($"Usuario {request.UserId} no encontrado.");
            await _emailService.SendCustomNotification(user.Email, message);

            // 6) Actualizar estado
            notif.Status = NotificationStatus.Sent;
            notif.SentAt = DateTime.Now;
            await _repo.Update(notif);
        }
    }
}
