using LinearPMBackend.DTOs.Tasks;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _service;

        public TasksController(TaskService service)
        {
            _service = service;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.CreateTaskAsync(req, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterTasks([FromQuery] string? status, [FromQuery] string? priority, [FromQuery] int? assignee, [FromQuery] int? projectId)
        {
            try
            {
                var result = await _service.FilterTasksAsync(GetUserId(), status, priority, assignee, projectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetTasksByProject(int projectId)
        {
            try
            {
                var result = await _service.GetTasksByProjectAsync(projectId, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetTask(int taskId)
        {
            try
            {
                var result = await _service.GetTaskByIdAsync(taskId, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}")]
        public async Task<IActionResult> UpdateTask(int taskId, [FromBody] UpdateTaskRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.UpdateTaskAsync(taskId, req, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}/status")]
        public async Task<IActionResult> ChangeStatus(int taskId, [FromBody] ChangeStatusRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.ChangeStatusAsync(taskId, req, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}/assignee")]
        public async Task<IActionResult> ChangeAssignee(int taskId, [FromBody] ChangeAssigneeRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.ChangeAssigneeAsync(taskId, req, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}/project")]
        public async Task<IActionResult> MoveProject(int taskId, [FromBody] MoveProjectRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.MoveToProjectAsync(taskId, req, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}/archive")]
        public async Task<IActionResult> ArchiveTask(int taskId)
        {
            try
            {
                var result = await _service.ArchiveTaskAsync(taskId, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{taskId}/restore")]
        public async Task<IActionResult> RestoreTask(int taskId)
        {
            try
            {
                var result = await _service.RestoreTaskAsync(taskId, GetUserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            try
            {
                await _service.DeleteTaskAsync(taskId, GetUserId());
                return Ok(new { message = "Task deleted permanently" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
