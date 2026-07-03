using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _testService;
        public UserController(IUserService testService)
        {
            _testService = testService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _testService.GetAll();
            return Ok(models);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var model = await _testService.GetById(id);
                return Ok(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();

            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserModel model)
        {
            await _testService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] UserModel model)
        {
            try
            {
                await _testService.Update(id, model);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound();
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _testService.Delete(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return NotFound();
            }
            
        }
    }
}