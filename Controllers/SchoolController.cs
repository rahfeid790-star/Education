using Education.Interfaces;
using Education.Models.DTOs;
using Education.Models.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolRepository _schoolRepo;

        public SchoolController(ISchoolRepository schoolRepo)
        {
            _schoolRepo = schoolRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var schools = await _schoolRepo.GetAllAsync();
            var schoolDto = schools.Select(s => s.ToSchoolDto()).ToList();
            return Ok(schoolDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var school = await _schoolRepo.GetByIdAsync(id);
            if (school == null)
            {
                return NotFound($"School with Id {id} not found.");
            }

            return Ok(school.ToSchoolDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SchoolRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var schoolModel = dto.ToSchoolFromRequestDto();
            await _schoolRepo.CreateAsync(schoolModel);

            return CreatedAtAction(nameof(GetById), new { id = schoolModel.Id }, schoolModel.ToSchoolDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SchoolRequestDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var schoolModel = await _schoolRepo.UpdateAsync(id, updateDto);
            if (schoolModel == null)
            {
                return NotFound($"School with Id {id} not found.");
            }

            return Ok(schoolModel.ToSchoolDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var schoolModel = await _schoolRepo.DeleteAsync(id);
            if (schoolModel == null)
            {
                return NotFound($"School with Id {id} not found.");
            }

            return Ok(new { message = "School soft-deleted successfully." });
        }
    }
}