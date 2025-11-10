using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirstApi.Data;
using FirstApi.Models;
using FirstApi.Services;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IService<Role> _service;

        public RoleController(IService<Role> service) => _service = service;

        [HttpGet] //Get All 
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(await _service.GetAllAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")] //Get One
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                return Ok(await _service.GetByIdAsync(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost] //Add 
        public async Task<IActionResult> Add([FromBody] Role content)
        {
            try
            {
                await _service.AddAsync(content);
                return CreatedAtAction(nameof(Get), new { id = content.Id }, content);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")] //Update 
        public async Task<IActionResult> Update(int id, [FromBody] Role content)
        {
            try
            {
                if (id != content.Id) 
                    return BadRequest(new { message = "ID ne correspond pas." });

                await _service.UpdateAsync(content);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")] //Delete User
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{role}")]
        public async Task<IActionResult> GetByRole(string role)
        {
            try
            {
                return Ok(await _service.GetByConditionAsync(u => u.RoleName.Contains(role)));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("exists")]
        public async Task<IActionResult> Search([FromQuery(Name = "roleName")] string role)
        {
            try
            {
                bool exists = await _service.ExistsAsync(u => u.RoleName == role);
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

    }

}