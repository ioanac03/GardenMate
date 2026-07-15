using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var models = await _userService.GetAll();
            return Ok(models);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(Guid userId)
        {

            var model = await _userService.GetById(userId);
            return Ok(model);

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserCreateModel model)
        {
            await _userService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [Authorize]
        [HttpPut("{userId}")]
        public async Task<IActionResult> Put(Guid userId, [FromBody] UserCreateModel model)
        {

            await _userService.Update(userId, model);
            return NoContent();


        }

        [Authorize]
        [HttpDelete("{userId}")]
        // Daca stergem un User, atunci se vor sterge si plantele care au Plants.UserID = User.
        // Se pot sterge plantele unui User, individual, din CRUD-ul de la Plants.
        public async Task<IActionResult> Delete(Guid userId)
        {

            await _userService.Delete(userId);
            return NoContent();
        }
    }
}