using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;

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
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PlantCreateModel model, Guid userId, SoilType soil, Water waterFreq, PlantLocation location, PlantType type, Difficulty difficulty)
        {

            await _plantService.Create(model, userId, soil, waterFreq, location, type, difficulty);
            return CreatedAtAction(nameof(Get), model);

        }
        [HttpPut("{plantId}")]
        public async Task<IActionResult> Put(Guid plantId, [FromBody] PlantCreateModel model, SoilType soil, Water waterFreq, PlantLocation location, PlantType type, Difficulty difficulty)
        {
            await _plantService.Update(plantId, model, soil, waterFreq, location, type, difficulty);
            return NoContent();

        }
        [HttpDelete("{plantId}")]
        // Putem sterge plantele individual de la User, dar daca stergem User-ul, se vor sterge si plantele asociate lui.
        public async Task<IActionResult> Delete(Guid plantId)
        {

            await _plantService.Delete(plantId);
            return NoContent();

        }
    }
}
