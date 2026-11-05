using Education.Interfaces;
using Education.Models.DTOs;
using Education.Models.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherRepository _teacherRepo;
        private readonly ISchoolRepository _schoolRepo;

        public TeacherController(ITeacherRepository teacherRepo, ISchoolRepository schoolRepo)
        {
            _teacherRepo = teacherRepo;
            _schoolRepo = schoolRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await _teacherRepo.GetAllAsync();
            var teacherDto = teachers.Select(t => t.ToTeacherDto()).ToList();
            return Ok(teacherDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var teacher = await _teacherRepo.GetByIdAsync(id);
            if (teacher == null)
            {
                return NotFound($"Teacher with Id {id} not found.");
            }

            return Ok(teacher.ToTeacherDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeacherRequestDto dto)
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

            var teacherModel = dto.ToTeacherFromRequestDto(dto.SchoolId);
            await _teacherRepo.CreateAsync(teacherModel);

            return CreatedAtAction(nameof(GetById), new { id = teacherModel.Id }, teacherModel.ToTeacherDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] TeacherRequestDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var teacherModel = await _teacherRepo.UpdateAsync(id, updateDto);
            if (teacherModel == null)
            {
                return NotFound($"Teacher with Id {id} not found.");
            }

            return Ok(teacherModel.ToTeacherDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var teacherModel = await _teacherRepo.DeleteAsync(id);
            if (teacherModel == null)
            {
                return NotFound($"Teacher with Id {id} not found.");
            }

            return Ok(new { message = "Teacher soft-deleted successfully." });
        }
    }
}