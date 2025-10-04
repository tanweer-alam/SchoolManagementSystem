using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Services;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly SubjectService _subjectService;

        public SubjectController(SubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subject>>> GetAll()
        {
            var subjects = await _subjectService.GetAllSubjectsAsync();
            return Ok(subjects);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Subject>> GetById(int id)
        {
            var subject = await _subjectService.GetSubjectByIdAsync(id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }

        [HttpPost]
        public async Task<ActionResult<Subject>> Create([FromBody] Subject newSubject)
        {
            if (newSubject == null)
                return BadRequest();

            var createdSubject = await _subjectService.AddSubjectAsync(newSubject);
            return CreatedAtAction(nameof(GetById), new { id = createdSubject.SubjectId }, createdSubject);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Subject>> Update(int id, [FromBody] Subject updatedSubject)
        {
            if (updatedSubject == null || id != updatedSubject.SubjectId)
                return BadRequest();

            var existing = await _subjectService.GetSubjectByIdAsync(id);
            if (existing == null)
                return NotFound();

            var subject = await _subjectService.UpdateSubjectAsync(updatedSubject);
            return Ok(subject);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _subjectService.GetSubjectByIdAsync(id);
            if (existing == null)
                return NotFound();

            var deleted = await _subjectService.DeleteSubjectAsync(id);
            if (!deleted)
                return StatusCode(500, "Failed to delete subject.");

            return NoContent();
        }
    }
}
