using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using System.Security.Claims;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        public CommentController(ICommentService testService)
        {
            _commentService = testService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _commentService.GetAll();
            return Ok(models);
        }
        [HttpGet("{commentId}")]
        public async Task<IActionResult> Get(Guid commentId)
        {
            var model = await _commentService.GetById(commentId);
            return Ok(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CommentModel>> Post([FromBody] CommentCreateModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            model.IdUser = userId;
            var createdComment = await _commentService.Create(model);
            return CreatedAtAction(nameof(Get), new { id = createdComment.Id }, createdComment);

        }

        [Authorize]
        [HttpPut("{commentId}")]
        public async Task<IActionResult> Put(Guid commentId, [FromBody] CommentCreateModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _commentService.Update(commentId, model, userId);
            return NoContent();

        }

        [Authorize]
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> Delete(Guid commentId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _commentService.Delete(commentId, userId);
            return NoContent();

        }
    }
}
