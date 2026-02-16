using LinearPMBackend.DTOs.Projects;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("projects")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectService _service;

        public ProjectsController(ProjectService service)
        {
            _service = service;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectRequest req)
        {
            try
            {
                var result = await _service.CreateProjectAsync(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterProjects([FromQuery] string? status)
        {
            try
            {
                var result = await _service.FilterProjectsAsync(GetUserId(), status);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("team/{teamId}")]
        public async Task<IActionResult> GetTeamProjects(int teamId)
        {
            try
            {
                var result = await _service.GetProjectsByTeamAsync(teamId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetProject(int projectId)
        {
            try
            {
                var result = await _service.GetProjectByIdAsync(projectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{projectId}")]
        public async Task<IActionResult> UpdateProject(int projectId, UpdateProjectRequest req)
        {
            try
            {
                var result = await _service.UpdateProjectAsync(projectId, req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{projectId}/archive")]
        public async Task<IActionResult> ArchiveProject(int projectId)
        {
            try
            {
                var result = await _service.ArchiveProjectAsync(projectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{projectId}/restore")]
        public async Task<IActionResult> RestoreProject(int projectId)
        {
            try
            {
                var result = await _service.RestoreProjectAsync(projectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{projectId}")]
        public async Task<IActionResult> DeleteProject(int projectId)
        {
            try
            {
                await _service.DeleteProjectAsync(projectId);
                return Ok(new { message = "Project deleted permanently" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
