using Education.Data;
using Education.Interfaces;
using Education.Models;
using Education.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Education.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Where(s => !s.IsDeleted)
                .Include(s => s.School)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.School)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<Student> CreateAsync(Student studentModel)
        {
            await _context.Students.AddAsync(studentModel);
            await _context.SaveChangesAsync();
            return studentModel;
        }

        public async Task<Student?> UpdateAsync(int id, StudentRequestDto studentDto)
        {
            var existingStudent = await _context.Students.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (existingStudent == null)
            {
                return null;
            }

            existingStudent.Name = studentDto.Name;
            existingStudent.Age = studentDto.Age;
            existingStudent.Grade = studentDto.Grade;
            existingStudent.SchoolId = studentDto.SchoolId;

            await _context.SaveChangesAsync();
            return existingStudent;
        }

        public async Task<Student?> DeleteAsync(int id)
        {
            var studentModel = await _context.Students.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (studentModel == null)
            {
                return null;
            }

            studentModel.IsDeleted = true;
            await _context.SaveChangesAsync();
            return studentModel;
        }

        public async Task<bool> StudentExistsAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.Id == id && !s.IsDeleted);
        }
    }
}