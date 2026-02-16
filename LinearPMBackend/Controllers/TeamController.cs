using LinearPMBackend.DTOs;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("teams")]
    [Authorize]
    public class TeamController : ControllerBase
    {
        private readonly TeamService _teamService;

        public TeamController(TeamService teamService)
        {
            _teamService = teamService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> CreateTeam(CreateTeamRequest request)
        {
            try
            {
                var result = await _teamService.CreateTeamAsync(GetUserId(), request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{teamId}")]
        public async Task<IActionResult> GetTeam(int teamId)
        {
            try
            {
                return Ok(await _teamService.GetTeamAsync(teamId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{teamId}")]
        public async Task<IActionResult> UpdateTeam(int teamId, UpdateTeamRequest request)
        {
            try
            {
                return Ok(await _teamService.UpdateTeamAsync(teamId, request));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{teamId}")]
        public async Task<IActionResult> DeleteTeam(int teamId)
        {
            try
            {
                await _teamService.DeleteTeamAsync(teamId);
                return Ok(new { message = "Team archived successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{teamId}/members")]
        public async Task<IActionResult> GetMembers(int teamId)
        {
            try
            {
                return Ok(await _teamService.GetTeamMembersAsync(teamId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{teamId}/members")]
        public async Task<IActionResult> AddMember(int teamId, AddMemberRequest request)
        {
            try
            {
                await _teamService.AddMemberAsync(teamId, request);
                return Ok(new { message = "Member added successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{teamId}/members/{userId}")]
        public async Task<IActionResult> RemoveMember(int teamId, int userId)
        {
            try
            {
                await _teamService.RemoveMemberAsync(teamId, userId);
                return Ok(new { message = "Member removed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-teams")]
        public async Task<IActionResult> GetMyTeams()
        {
            try
            {
                var teams = await _teamService.GetUserTeamsAsync(GetUserId());
                return Ok(teams);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
