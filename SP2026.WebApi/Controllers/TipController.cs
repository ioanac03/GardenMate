using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Security.Claims;
using static SP2026.Infrastructure.Entities.TipEntity;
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


        [HttpGet("plant/{plantId}")]
        public async Task<IActionResult> GetByPlantId(Guid plantId)
        {

            var model = await _tipService.GetByPlantId(plantId);
            return Ok(model);

        }

        [HttpGet("plantName/{plantName}")]
        public async Task<IActionResult> GetByPlantName(string plantName)
        {
            var model = await _tipService.GetByPlantName(plantName);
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
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            model.IdUser = userId;
            await _tipService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [Authorize]
        [HttpPut("{tipId}")]
        public async Task<IActionResult> Put(Guid tipId, [FromBody] TipCreateModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _tipService.Update(tipId, model, userId);
            return NoContent();

        }

        [Authorize]
        [HttpDelete("{tipId}")]
        public async Task<IActionResult> Delete(Guid tipId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _tipService.Delete(tipId,userId);
            return NoContent();
        }
    }
}