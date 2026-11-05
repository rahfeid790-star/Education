using Education.Data;
using Education.Interfaces;
using Education.Models;
using Education.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Education.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;

        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.Teachers
                .Where(t => !t.IsDeleted)
                .Include(t => t.School)
                .Include(t => t.Subjects)
                .ToListAsync();
        }

        public async Task<Teacher?> GetByIdAsync(int id)
        {
            return await _context.Teachers
                .Include(t => t.School)
                .Include(t => t.Subjects)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }

        public async Task<Teacher> CreateAsync(Teacher teacherModel)
        {
            await _context.Teachers.AddAsync(teacherModel);
            await _context.SaveChangesAsync();
            return teacherModel;
        }

        public async Task<Teacher?> UpdateAsync(int id, TeacherRequestDto teacherDto)
        {
            var existingTeacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            if (existingTeacher == null)
            {
                return null;
            }

            existingTeacher.Name = teacherDto.Name;
            existingTeacher.Email = teacherDto.Email;
            existingTeacher.Salary = teacherDto.Salary;
            existingTeacher.SchoolId = teacherDto.SchoolId;

            await _context.SaveChangesAsync();
            return existingTeacher;
        }

        public async Task<Teacher?> DeleteAsync(int id)
        {
            var teacherModel = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            if (teacherModel == null)
            {
                return null;
            }

            teacherModel.IsDeleted = true;
            await _context.SaveChangesAsync();
            return teacherModel;
        }

        public async Task<bool> TeacherExistsAsync(int id)
        {
            return await _context.Teachers.AnyAsync(t => t.Id == id && !t.IsDeleted);
        }
    }
}