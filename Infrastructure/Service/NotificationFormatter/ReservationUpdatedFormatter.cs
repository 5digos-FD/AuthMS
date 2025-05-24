using Application.Dtos.Notification;
using Application.Interfaces.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Service.NotificationFormatter
{
    //public class ReservationUpdatedFormatter : INotificationFormatter
    //{
    //    private static readonly JsonSerializerOptions _opts = new()
    //    {
    //        PropertyNameCaseInsensitive = true
    //    };

    //    public bool CanHandle(NotificationType type) =>
    //        type == NotificationType.ReservationUpdated; // asume que tienes este enum

    //    public Task<string> FormatAsync(Notification n, User user)
    //    {
    //        var dto = JsonSerializer.Deserialize<ReservationPayload>(n.Payload!, _opts)
    //                  ?? throw new InvalidOperationException("Payload inválido");

    //        return Task.FromResult(
    //            $"Hola {user.FirstName} {user.LastName}, tu reserva ha sido actualizada:\n" +
    //            $"- N° de reserva: {dto.ReservationId}\n" +
    //            $"- Recogida en: «{dto.PickupBranchName}» el día {dto.StartTime:dd/MM/yyyy HH:mm} hs\n" +
    //            $"- Devolución en: «{dto.DropOffBranchName}» el día {dto.EndTime:dd/MM/yyyy HH:mm} hs"
    //        );

    //    }
    //}


    public class ReservationUpdatedFormatter : INotificationFormatter
    {
        private static readonly JsonSerializerOptions _opts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public bool CanHandle(NotificationType type) =>
            type == NotificationType.ReservationUpdated;

        //public Task<string> FormatAsync(Notification n, User user)
        //{
        //    var dto = JsonSerializer.Deserialize<ReservationPayload>(n.Payload!, _opts)
        //              ?? throw new InvalidOperationException("Payload inválido");

        //    var sb = new StringBuilder();
        //    sb.AppendLine($"Hola {user.FirstName} {user.LastName},");
        //    sb.AppendLine();
        //    sb.AppendLine("✅ Tu reserva ha sido *actualizada* correctamente.");
        //    sb.AppendLine();
        //    sb.AppendLine("🔄 Detalles de la reserva:");
        //    sb.AppendLine($"🆔  ID de Reserva:  {dto.ReservationId}");
        //    sb.AppendLine($"📍  Sucursal de Recogida:  {dto.PickupBranchName}");
        //    sb.AppendLine($"🏁  Sucursal de Devolución:  {dto.DropOffBranchName}");
        //    sb.AppendLine($"🗓️  Inicio:  {dto.StartTime:dd/MM/yyyy HH:mm}");
        //    sb.AppendLine($"⏰  Fin:  {dto.EndTime:dd/MM/yyyy HH:mm}");
        //    sb.AppendLine();
        //    sb.AppendLine("¡Gracias por elegir Rentify!");

        //    return Task.FromResult(sb.ToString());
        //}


        //public Task<string> FormatAsync(Notification n, User user)
        //{
        //    var dto = JsonSerializer.Deserialize<ReservationPayload>(n.Payload!, _opts)
        //              ?? throw new InvalidOperationException("Payload inválido");

        //    var html = $@"
        //    <html>
        //      <body>
        //        <p>Hola {user.FirstName} {user.LastName},</p>
        //        <p>✅ Tu reserva ha sido <b>actualizada</b> correctamente.</p>
        //        <hr/>
        //        <p>🔄 Detalles de la reserva:</p>
        //        <ul>
        //          <li>🆔  ID de Reserva:  <b>{dto.ReservationId}</b></li>
        //          <li>📍  Sucursal de Recogida:  <b>{dto.PickupBranchName}</b></li>
        //          <li>🏁  Sucursal de Devolución:  <b>{dto.DropOffBranchName}</b></li>
        //          <li>🗓️  Inicio:  <b>{dto.StartTime:dd/MM/yyyy HH:mm}</b></li>
        //          <li>⏰  Fin:  <b>{dto.EndTime:dd/MM/yyyy HH:mm}</b></li>
        //        </ul>
        //        <p>¡Gracias por elegir Rentify!</p>
        //      </body>
        //    </html>";

        //    return Task.FromResult(html);
        //}


        public Task<string> FormatAsync(Notification n, User user)
        {
            var dto = JsonSerializer.Deserialize<ReservationPayload>(n.Payload!, _opts)
                      ?? throw new InvalidOperationException("Payload inválido");

            var html = $@"
            <html>
              <body>
                <p>Hola {user.FirstName} {user.LastName},</p>
                <p>✅ Tu reserva ha sido <b>actualizada</b> correctamente.</p>
                <hr/>
                <p>🔄 Detalles de la reserva:</p>                
                <p>🆔  ID de Reserva:  <b>{dto.ReservationId}</b></p>
                <p>📍  Sucursal de Recogida:  <b>{dto.PickupBranchName}</b></p>
                <p>🏁  Sucursal de Devolución:  <b>{dto.DropOffBranchName}</b></p>
                <p>🗓️  Inicio:  <b>{dto.StartTime:dd/MM/yyyy HH:mm} hs</b></p>
                <p>⏰  Fin:  <b>{dto.EndTime:dd/MM/yyyy HH:mm} hs</b></p>
                <br>

                <p>¡Gracias por elegir Rentify!</p>
              </body>
            </html>";

            return Task.FromResult(html);
        }
    }
}
