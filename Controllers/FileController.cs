using File_Upload_API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace File_Upload_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileService _service;
        public FileController(IFileService service)
        {
            _service = service;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var result = await _service.UploadFileAsync(file);

            return Ok(new
            {
                message = "File uploaded",
                result.Id,
                result.FileName
            });
        }
        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var (bytes, contentType, fileName) =
                await _service.DownloadFileAsync(id);

            return File(bytes, contentType, fileName);
        }
    }
}
