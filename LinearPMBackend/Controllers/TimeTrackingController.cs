using LinearPMBackend.Services;
using LinearPMBackend.DTOs.TimeTracking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("tasks/{taskId}/timer")]
    [Authorize]
    public class TimeTrackingController : ControllerBase
    {
        private readonly TimeTrackingService _service;

        public TimeTrackingController(TimeTrackingService service)
        {
            _service = service;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("start")]
        public async Task<IActionResult> Start(int taskId)
        {
            try
            {
                var res = await _service.StartTimerAsync(taskId, GetUserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("pause")]
        public async Task<IActionResult> Pause(int taskId)
        {
            try
            {
                var res = await _service.PauseTimerAsync(taskId, GetUserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("stop")]
        public async Task<IActionResult> Stop(int taskId)
        {
            try
            {
                var res = await _service.StopTimerAsync(taskId, GetUserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("heartbeat")]
        public async Task<IActionResult> Heartbeat(int taskId)
        {
            try
            {
                await _service.HeartbeatAsync(taskId, GetUserId());
                return Ok(new { message = "heartbeat received" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStatus(int taskId)
        {
            try
            {
                var res = await _service.GetTimerStatusAsync(taskId, GetUserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
