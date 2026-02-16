using LinearPMBackend.DTOs.Comments;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly CommentService _service;

        public CommentsController(CommentService service)
        {
            _service = service;
        }

        private int UserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /tasks/{taskId}/comments
        [HttpGet("tasks/{taskId}/comments")]
        public async Task<IActionResult> GetComments(int taskId)
        {
            try
            {
                var result = await _service.GetCommentsAsync(taskId, UserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST /tasks/{taskId}/comments
        [HttpPost("tasks/{taskId}/comments")]
        public async Task<IActionResult> AddComment(int taskId, CreateCommentRequest req)
        {
            try
            {
                var result = await _service.AddCommentAsync(taskId, req, UserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PATCH /comments/{commentId}
        [HttpPatch("comments/{commentId}")]
        public async Task<IActionResult> UpdateComment(int commentId, UpdateCommentRequest req)
        {
            try
            {
                var result = await _service.UpdateCommentAsync(commentId, req, UserId());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /comments/{commentId}
        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            try
            {
                await _service.DeleteCommentAsync(commentId, UserId());
                return Ok(new { message = "Comment deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
