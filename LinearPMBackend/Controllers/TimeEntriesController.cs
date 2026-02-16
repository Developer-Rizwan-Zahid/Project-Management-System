using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("tasks/{taskId}/time-entries")]
    [Authorize]
    public class TimeEntriesController : ControllerBase
    {
        private readonly TimeTrackingService _service;
        public TimeEntriesController(TimeTrackingService service)
        {
            _service = service;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /tasks/{taskId}/time-entries?userId=optional
        [HttpGet]
        public async Task<IActionResult> GetEntries(int taskId, [FromQuery] int? userId)
        {
            var res = await _service.GetTimeEntriesAsync(taskId, GetUserId(), userId);
            return Ok(res);
        }
    }
}
