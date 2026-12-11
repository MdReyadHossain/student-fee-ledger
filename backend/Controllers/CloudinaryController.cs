using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Services;
using Microsoft.AspNetCore.Mvc;
using Sprache;

namespace backend_asp_template.Controllers
{
    [ApiController]
    [Route("api/bucket")]
    public class CloudinaryController : Controller
    {
        private readonly ICloudinaryService _cloudinaryService;

        public CloudinaryController(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        [HttpPost("upload/image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return StatusCode(400, ApiResponse<object>.FailureResponse(400, "File not found to upload!"));
                }
                else if (!file.ContentType.StartsWith("image/"))
                {
                    return StatusCode(400, ApiResponse<object>.FailureResponse(400, "Invalid file type!"));
                }
                var result = await _cloudinaryService.UploadImageAsync(file);
                if (result.Success)
                {
                    return StatusCode(200, ApiResponse<object>.SuccessResponse(201, result?.Message!, result?.Data!));
                }
                return StatusCode(400, ApiResponse<object>.FailureResponse(400, result?.Message!));
            }
            catch
            {
                return StatusCode(500, ApiResponse<object>.FailureResponse());
            }
        }

        [HttpPost("upload/file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return StatusCode(400, ApiResponse<object>.FailureResponse(400, "File not found to upload!"));
                }
                var result = await _cloudinaryService.UploadFileAsync(file);
                if (result.Success)
                {
                    return StatusCode(200, ApiResponse<object>.SuccessResponse(201, result?.Message!, result?.Data!));
                }
                return StatusCode(400, ApiResponse<object>.FailureResponse(400, result?.Message!));
            }
            catch
            {
                return StatusCode(500, ApiResponse<object>.FailureResponse());
            }
        }

        [HttpGet("files")]
        public async Task<IActionResult> ListFiles([FromQuery] string folder)
        {
            try
            {
                if (string.IsNullOrEmpty(folder))
                {
                    return StatusCode(400, ApiResponse<object>.FailureResponse(400, "Folder not selected!"));
                }
                var result = await _cloudinaryService.ListFilesOfFolderAsync(folder);
                if (result.Success)
                {
                    return StatusCode(200, ApiResponse<object>.SuccessResponse(200, result?.Message!, result?.Data!));
                }
                return StatusCode(400, ApiResponse<object>.SuccessResponse(400, result?.Message!, result?.Data!));
            }
            catch
            {
                return StatusCode(500, ApiResponse<object>.FailureResponse());
            }
        }

        [HttpDelete("delete/file")]
        public async Task<IActionResult> DeleteFile([FromQuery] string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return StatusCode(400, ApiResponse<object>.FailureResponse(400, "ID not found!"));
                }

                var result = await _cloudinaryService.DeleteFileAsync(id);
                if (result.Success)
                {
                    return StatusCode(200, ApiResponse<object>.SuccessResponse(201, result?.Message!, result?.Data!));
                }
                return StatusCode(400, ApiResponse<object>.FailureResponse(400, result?.Message!));
            }
            catch
            {
                return StatusCode(500, ApiResponse<object>.FailureResponse());
            }
        }
    }
}
