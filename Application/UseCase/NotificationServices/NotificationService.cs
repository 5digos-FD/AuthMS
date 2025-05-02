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


        public async Task EnqueueEvent(NotificationEventRequest request)
        {
            // 1. Validar y parsear EventType
            if (!Enum.TryParse<NotificationType>(request.EventType, out var type))
                throw new InvalidOperationException($"Tipo de evento '{request.EventType}' inválido.");

            // 1.1. Persistir notificación en BD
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

            // 2. Enviar email inmediato si corresponde
            var user = await _userQuery.GetUserById(request.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario {request.UserId} no encontrado.");

            string email = user.Email;
            switch (type)
            {
                case NotificationType.ReservationCreated:
                    // ejemplo: reenviar como mensaje genérico
                    await _emailService.SendCustomNotification(email, request.Payload.ToString());
                    break;
                case NotificationType.PaymentSucceeded:
                    await _emailService.SendCustomNotification(email, request.Payload.ToString());
                    break;
                case NotificationType.Reminder:
                    await _emailService.SendCustomNotification(email, request.Payload.ToString());
                    break;
                case NotificationType.Overdue:
                    await _emailService.SendCustomNotification(email, request.Payload.ToString());
                    break;
                case NotificationType.Custom:
                    await _emailService.SendCustomNotification(email, request.Payload.ToString());
                    break;
                default:
                    throw new InvalidOperationException($"Tipo de notificación {type} no soportado.");
            }

            // 3. Actualizar estado a 'Sent'
            notif.Status = NotificationStatus.Sent;
            notif.SentAt = DateTime.Now;
            await _repo.Update(notif);
        }
    }
}
