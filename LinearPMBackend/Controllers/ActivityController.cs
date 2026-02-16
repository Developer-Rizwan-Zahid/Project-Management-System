using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("")]
    [Authorize]
    public class ActivityController : ControllerBase
    {
        private readonly ActivityLogService _activity;

        public ActivityController(ActivityLogService activity)
        {
            _activity = activity;
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("tasks/{taskId}/activity")]
        public async Task<IActionResult> GetTaskActivity(int taskId)
        {
            try
            {
                var res = await _activity.GetTaskActivityAsync(taskId, UserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("projects/{projectId}/activity")]
        public async Task<IActionResult> GetProjectActivity(int projectId)
        {
            try
            {
                var res = await _activity.GetProjectActivityAsync(projectId, UserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not authorized", StringComparison.OrdinalIgnoreCase))
                    return Forbid();
                if (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }
    }
}




