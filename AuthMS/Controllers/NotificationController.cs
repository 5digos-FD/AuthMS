using Application.Dtos.Request;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthMS.Controllers
{
    [Route("api/v1/notifications/events")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notif;

        public NotificationController(INotificationService notif)
        {
            _notif = notif;
        }


        [HttpPost]
        public async Task<IActionResult> PostEvent([FromBody] NotificationEventRequest request)
        {
            await _notif.EnqueueEvent(request);
            return Accepted();
        }
    }
}
