using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using System.Security.Claims;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantController : Controller
    {
        private readonly IPlantService _plantService;

        public PlantController(IPlantService plantService)
        {
            _plantService = plantService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _plantService.GetAll();
            return Ok(models);
        }
        [HttpGet("{plantId}")]
        public async Task<IActionResult> Get(Guid plantId)
        {

            var model = await _plantService.GetById(plantId);
            return Ok(model);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PlantCreateModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            model.IdUser = userId;
            await _plantService.Create(model);
            return CreatedAtAction(nameof(Get), model);

        }
        [Authorize]
        [HttpPut("{plantId}")]
        public async Task<IActionResult> Put(Guid plantId, [FromBody] PlantCreateModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _plantService.Update(plantId, model, userId);
            return NoContent();

        }
        [Authorize]
        [HttpDelete("{plantId}")]
        // Putem sterge plantele individual de la User, dar daca stergem User-ul, se vor sterge si plantele asociate lui.
        public async Task<IActionResult> Delete(Guid plantId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _plantService.Delete(plantId,userId);
            return NoContent();

        }
    }
}
