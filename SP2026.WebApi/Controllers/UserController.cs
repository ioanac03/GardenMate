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

        [HttpGet("{id}")]
        // 
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var model = await _userService.GetById(id);
                return Ok(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();

            }
        }

        [HttpPost]
        // Cand cream un User JSON de la Plants este irelevant, poti sa-l stergi, modificarile pentru plante se fac din CRUD-ul de la Plants
        public async Task<IActionResult> Post([FromBody] UserModel model)
        {
            await _userService.Create(model);
            return CreatedAtAction(nameof(Get), model);
        }

        [HttpPut("{id}")]
        // JSON de la Plants poti sa-l stergi, modificarile pentru plante se fac din CRUD-ul de la Plants
        public async Task<IActionResult> Put(Guid id, [FromBody] UserModel model)
        {
            try
            {
                await _userService.Update(id, model);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound();
            }

        }

        [HttpDelete("{id}")]
        // Daca stergem un User, atunci se vor sterge si plantele care au Plants.UserID = User.
        // Se pot sterge plantele unui User, individual, din CRUD-ul de la Plants.
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _userService.Delete(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return NotFound();
            }
            
        }
    }
}