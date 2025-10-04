using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Services;
using SchoolManagementSystem.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassController : ControllerBase
    {
        private readonly ClassService _classService;

        public ClassController(ClassService classService)
        {
            _classService = classService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Class>>> GetAll()
        {
            var classes = await _classService.GetAllClassesAsync();
            return Ok(classes);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Class>> GetById(int id)
        {
            var classEntity = await _classService.GetClassByIdAsync(id);
            if (classEntity == null)
                return NotFound();
            return Ok(classEntity);
        }

        [HttpPost]
        public async Task<ActionResult<Class>> Create([FromBody] Class newClass)
        {
            if (newClass == null)
                return BadRequest();

            var createdClass = await _classService.AddClassAsync(newClass);
            return CreatedAtAction(nameof(GetById), new { id = createdClass.ClassId }, createdClass);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Class>> Update(int id, [FromBody] Class updatedClass)
        {
            if (updatedClass == null || id != updatedClass.ClassId)
                return BadRequest();

            var existing = await _classService.GetClassByIdAsync(id);
            if (existing == null)
                return NotFound();

            var classEntity = await _classService.UpdateClassAsync(updatedClass);
            return Ok(classEntity);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _classService.GetClassByIdAsync(id);
            if (existing == null)
                return NotFound();

            var deleted = await _classService.DeleteClassAsync(id);
            if (!deleted)
                return StatusCode(500, "Failed to delete class.");

            return NoContent();
        }
    }
}
