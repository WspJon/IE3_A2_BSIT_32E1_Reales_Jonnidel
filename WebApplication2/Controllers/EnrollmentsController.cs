using Microsoft.AspNetCore.Mvc;
using IE3_P1.DTO.Enrolments;
using IE3_P1.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IE3_P1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentsRepository _repository;

        public EnrollmentsController(IEnrollmentsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetEnrollmentDetailDTO>>> GetEnrollments()
        {
            var enrollments = await _repository.GetAllAsync();
            return Ok(enrollments);
        }

        [HttpPost]
        public async Task<ActionResult<CreateEnrollmentResponse>> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _repository.CreateAsync(request);
            return CreatedAtAction(nameof(GetEnrollmentById), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetEnrollmentDetailDTO>> GetEnrollmentById(int id)
        {
            var enrollment = await _repository.GetByIdAsync(id);
            if (enrollment == null) return NotFound();
            return Ok(enrollment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _repository.UpdateAsync(id, request);
                var updated = await _repository.GetByIdAsync(id);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return Ok(new { deleted = true });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
