using LinearPMBackend.DTOs.Files;
using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("files")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly FileService _files;

        public FilesController(FileService files)
        {
            _files = files;
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadFileRequest request)
        {
            try
            {
                var res = await _files.UploadAsync(UserId(), request, Request.Scheme, Request.Host.Value ?? string.Empty);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("~/tasks/{taskId}/files")]
        public async Task<IActionResult> GetTaskFiles(int taskId)
        {
            try
            {
                var res = await _files.GetFilesForTaskAsync(taskId, UserId(), Request.Scheme, Request.Host.Value ?? string.Empty);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{fileId}")]
        public async Task<IActionResult> Download(int fileId)
        {
            try
            {
                var (path, contentType, downloadName) = await _files.DownloadAsync(fileId, UserId());
                return PhysicalFile(path, contentType, downloadName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{fileId}")]
        public async Task<IActionResult> Delete(int fileId)
        {
            try
            {
                await _files.DeleteAsync(fileId, UserId());
                return Ok(new { message = "File deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

