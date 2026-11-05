using Education.Interfaces;
using Education.Models.DTOs;
using Education.Models.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectRepository _subjectRepo;
        private readonly ITeacherRepository _teacherRepo;

        public SubjectController(ISubjectRepository subjectRepo, ITeacherRepository teacherRepo)
        {
            _subjectRepo = subjectRepo;
            _teacherRepo = teacherRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await _subjectRepo.GetAllAsync();
            var subjectDto = subjects.Select(s => s.ToSubjectDto()).ToList();
            return Ok(subjectDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var subject = await _subjectRepo.GetByIdAsync(id);
            if (subject == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }

            return Ok(subject.ToSubjectDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SubjectRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var teacherExists = await _teacherRepo.TeacherExistsAsync(dto.TeacherId);
            if (!teacherExists)
            {
                return BadRequest("Associated Teacher not found.");
            }

            var subjectModel = dto.ToSubjectFromRequestDto(dto.TeacherId);
            await _subjectRepo.CreateAsync(subjectModel);

            return CreatedAtAction(nameof(GetById), new { id = subjectModel.Id }, subjectModel.ToSubjectDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SubjectRequestDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var subjectModel = await _subjectRepo.UpdateAsync(id, updateDto);
            if (subjectModel == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }

            return Ok(subjectModel.ToSubjectDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var subjectModel = await _subjectRepo.DeleteAsync(id);
            if (subjectModel == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }

            return Ok(new { message = "Subject soft-deleted successfully." });
        }
    }
}