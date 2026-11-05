using Education.Data;
using Education.Interfaces;
using Education.Models;
using Education.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Education.Repository
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly ApplicationDbContext _context;

        public SchoolRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<School>> GetAllAsync()
        {
            return await _context.Schools
                .Where(s => !s.IsDeleted)
                .Include(s => s.Students)
                .Include(s => s.Teachers)
                .ToListAsync();
        }

        public async Task<School?> GetByIdAsync(int id)
        {
            return await _context.Schools
                .Include(s => s.Students)
                .Include(s => s.Teachers)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<School> CreateAsync(School schoolModel)
        {
            await _context.Schools.AddAsync(schoolModel);
            await _context.SaveChangesAsync();
            return schoolModel;
        }

        public async Task<School?> UpdateAsync(int id, SchoolRequestDto schoolDto)
        {
            var existingSchool = await _context.Schools.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (existingSchool == null)
            {
                return null;
            }

            existingSchool.Name = schoolDto.Name;
            existingSchool.Address = schoolDto.Address;
            existingSchool.Phone = schoolDto.Phone;

            await _context.SaveChangesAsync();
            return existingSchool;
        }

        public async Task<School?> DeleteAsync(int id)
        {
            var schoolModel = await _context.Schools.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (schoolModel == null)
            {
                return null;
            }

            schoolModel.IsDeleted = true;
            await _context.SaveChangesAsync();
            return schoolModel;
        }

        public async Task<bool> SchoolExistsAsync(int id)
        {
            return await _context.Schools.AnyAsync(s => s.Id == id && !s.IsDeleted);
        }
    }
}