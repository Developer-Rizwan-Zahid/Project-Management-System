using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("search")]
    [Authorize]
    public class SearchController : ControllerBase
    {
        private readonly SearchService _search;

        public SearchController(SearchService search)
        {
            _search = search;
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("global")]
        public async Task<IActionResult> Global(string query)
        {
            try
            {
                var res = await _search.GlobalSearchAsync(query, UserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("tasks")]
        public async Task<IActionResult> Tasks(string query)
        {
            try
            {
                var res = await _search.SearchTasksAsync(query, UserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("projects")]
        public async Task<IActionResult> Projects(string query)
        {
            try
            {
                var res = await _search.SearchProjectsAsync(query, UserId());
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}




