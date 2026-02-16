using LinearPMBackend.DTOs;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var res = await _userService.GetUserByIdAsync(id);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /users/team/{teamId}
        [HttpGet("team/{teamId}")]
        public async Task<IActionResult> GetUsersByTeam(int teamId)
        {
            try
            {
                var currentUserId = GetUserId();

                // Authorization check: ensure current user is member of the team before listing
                var isMember = await _userService.IsMemberOfTeamAsync(teamId, currentUserId);
                if (!isMember) return Forbid();

                var res = await _userService.GetUsersByTeamAsync(teamId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest req)
        {
            try
            {
                var currentUserId = GetUserId();
                var res = await _userService.UpdateUserAsync(id, req, currentUserId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST /users/avatar
        [HttpPost("avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            try
            {
                var currentUserId = GetUserId();

                var scheme = Request.Scheme;
                var host = Request.Host.Value ?? string.Empty;

                var res = await _userService.UploadAvatarAsync(currentUserId, file, currentUserId, scheme, host);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
    }
}
