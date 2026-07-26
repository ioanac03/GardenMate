using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using System.Security.Claims;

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
        [Authorize]
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(IFormFile file,[FromForm] Guid userId, [FromForm] Guid plantId)
        {
            var model = await _imageService.Create(file, userId, plantId);
            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _imageService.GetAll();
            return Ok(models);
        }

        [HttpGet("{imageId}")]
        public async Task<IActionResult> Get(Guid imageId)
        {

            var model = await _imageService.GetById(imageId);
            return Ok(model);
        }

        [Authorize]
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
        [Authorize]
        [HttpDelete("{imageId}")]
        public async Task<IActionResult> Delete(Guid imageId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _imageService.Delete(imageId, userId);
            return NoContent();

        }
    }
}
