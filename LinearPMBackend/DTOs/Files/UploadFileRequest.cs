using Microsoft.AspNetCore.Http;

namespace LinearPMBackend.DTOs.Files
{
    public class UploadFileRequest
    {
        public int TaskId { get; set; }
        public IFormFile? File { get; set; }
    }
}

