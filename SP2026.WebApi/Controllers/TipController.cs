using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.TipEntity;
using SP2026.Infrastructure.Enums;
namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipController : Controller
    {
        private readonly ITipService _tipService;
        public TipController(ITipService testService)
        {
            _tipService = testService;
        }

        [EnableQuery]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _tipService.GetAll();
            return Ok(models);
        }

        [HttpGet("{tipId}")]
        public async Task<IActionResult> Get(Guid tipId)
        {

            var model = await _tipService.GetById(tipId);
            return Ok(model);

        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(CategoryType category)
        {

            var model = await _tipService.GetByCategory(category);
            return Ok(model);

        }

        [HttpGet("season/{season}")]
        public async Task<IActionResult> GetBySeason(SeasonType season)
        {

            var model = await _tipService.GetBySeason(season);
            return Ok(model);

        }

        [HttpGet("planttype/{plantType}")]
        public async Task<IActionResult> GetByType(PlantType plantType)
        {

            var model = await _tipService.GetByType(plantType);
            return Ok(model);
        }

        [HttpGet("difficulty/{difficulty}")]
        public async Task<IActionResult> GetByDifficulty(Difficulty difficulty)
        {

            var model = await _tipService.GetByDifficulty(difficulty);
            return Ok(model);

        }

        [HttpGet("plant/{plantId}")]
        public async Task<IActionResult> GetByPlantId(Guid plantId)
        {

            var model = await _tipService.GetByPlantId(plantId);
            return Ok(model);

        }

        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> SearchByKeyword(string keyword)
        {

            var model = await _tipService.SearchByKeyword(keyword);
            return Ok(model);

        }

        /*[HttpGet("filter")]
        public async Task<IActionResult> FilterTips(
                    [FromQuery] TipEntity.CategoryType? category,
                    [FromQuery] TipEntity.SeasonType? season,
                    [FromQuery] Difficulty? difficulty,
                    [FromQuery] PlantType? plantType,
                    [FromQuery] string? keyword)
        {
            var result = await _tipService.FilterTips(
                category,
                season,
                difficulty,
                plantType,
                keyword);

            return Ok(result);
        }*/

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TipCreateModel model)
        {
            await _tipService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [Authorize]
        [HttpPut("{tipId}")]
        public async Task<IActionResult> Put(Guid tipId, [FromBody] TipCreateModel model)
        {

            await _tipService.Update(tipId, model);
            return NoContent();

        }

        [Authorize]
        [HttpDelete("{tipId}")]
        public async Task<IActionResult> Delete(Guid tipId)
        {

            await _tipService.Delete(tipId);
            return NoContent();
        }
    }
}