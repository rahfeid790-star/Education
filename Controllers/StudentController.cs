using Education.Interfaces;
using Education.Models.DTOs;
using Education.Models.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepo;
        private readonly ISchoolRepository _schoolRepo;

        public StudentController(IStudentRepository studentRepo, ISchoolRepository schoolRepo)
        {
            _studentRepo = studentRepo;
            _schoolRepo = schoolRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _studentRepo.GetAllAsync();
            var studentDto = students.Select(s => s.ToStudentDto()).ToList();
            return Ok(studentDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var student = await _studentRepo.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            return Ok(student.ToStudentDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var schoolExists = await _schoolRepo.SchoolExistsAsync(dto.SchoolId);
            if (!schoolExists)
            {
                return BadRequest("Associated School not found.");
            }

            var studentModel = dto.ToStudentFromRequestDto(dto.SchoolId);
            await _studentRepo.CreateAsync(studentModel);

            return CreatedAtAction(nameof(GetById), new { id = studentModel.Id }, studentModel.ToStudentDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] StudentRequestDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studentModel = await _studentRepo.UpdateAsync(id, updateDto);
            if (studentModel == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            return Ok(studentModel.ToStudentDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var studentModel = await _studentRepo.DeleteAsync(id);
            if (studentModel == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            return Ok(new { message = "Student soft-deleted successfully." });
        }
    }
}