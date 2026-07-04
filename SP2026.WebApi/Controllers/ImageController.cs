using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : Controller
    {
        private readonly IImageService _imageService;
        private readonly IFileService _fileService;
        public ImageController(IFileService filesService, IImageService imageService)
        {
            _fileService = filesService;
            _imageService = imageService;
        }

        //for uploading a file
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(IFormFile file, Guid userId)
        {
            var fileName = await _fileService.UploadAsync(file);

            var model = new ImageModel
            {
                UserId = userId,
                FileName = fileName,
                FilePath = $"/uploads/images/{fileName}",
                ContentType = file.ContentType,
                UploadedAt = DateTime.UtcNow
            };

            await _imageService.Create(model);

            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _imageService.GetAll();
            return Ok(models);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var model = await _imageService.GetById(id);
                return Ok(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [AllowAnonymous]
        [HttpGet("download/{fileName}")]
        public IActionResult Download(string fileName)
        {
            var result = _fileService.GetFile(fileName);
            if (result == null)
            {
                return NotFound();
            }

            return PhysicalFile(result.FilePath, result.ContentType, result.FileName);
        }
    }
}
