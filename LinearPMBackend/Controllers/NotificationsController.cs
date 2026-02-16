using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("notifications")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notifications;

        public NotificationsController(NotificationService notifications)
        {
            _notifications = notifications;
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool unreadOnly = false)
        {
            try
            {
                var userId = UserId();
                var res = unreadOnly
                    ? await _notifications.GetUnreadAsync(userId)
                    : await _notifications.GetAllAsync(userId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                // Log the full exception for debugging
                return StatusCode(500, new { 
                    message = $"Error loading notifications: {ex.Message}",
                    innerException = ex.InnerException?.Message
                });
            }
        }

        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkRead(int id)
        {
            try
            {
                await _notifications.MarkReadAsync(UserId(), id);
                return Ok(new { message = "Notification marked as read" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _notifications.DeleteAsync(UserId(), id);
                return Ok(new { message = "Notification deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}




