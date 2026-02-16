using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("analytics/project")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsService _analyticsService;

        public AnalyticsController(AnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("{projectId}/time")]
        public async Task<IActionResult> GetTotalTime(int projectId)
        {
            var res = await _analyticsService.GetProjectTimeAsync(projectId, UserId());
            return Ok(res);
        }

        [HttpGet("{projectId}/time-by-user")]
        public async Task<IActionResult> GetTimeByUser(int projectId)
        {
            var res = await _analyticsService.GetProjectTimeByUserAsync(projectId, UserId());
            return Ok(res);
        }

        [HttpGet("{projectId}/time-by-task")]
        public async Task<IActionResult> GetTimeByTask(int projectId)
        {
            var res = await _analyticsService.GetProjectTimeByTaskAsync(projectId, UserId());
            return Ok(res);
        }
    }
}









