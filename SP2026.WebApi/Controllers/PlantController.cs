using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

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
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var model = await _plantService.GetById(id);
                return Ok(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PlantModel model)
        {
            try
            {
                await _plantService.Create(model);
                return CreatedAtAction(nameof(Get), model);
            }
            catch(Exception ex)
            {
                return NotFound();
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] PlantModel model)
        {
            try
            {
                await _plantService.Update(id, model);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
        [HttpDelete("{id}")]
        // Putem sterge plantele individual de la User, dar daca stergem User-ul, se vor sterge si plantele asociate lui.
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _plantService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
