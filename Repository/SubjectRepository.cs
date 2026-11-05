using Education.Data;
using Education.Interfaces;
using Education.Models;
using Education.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Education.Repository
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects
                .Where(s => !s.IsDeleted)
                .Include(s => s.Teacher)
                .ToListAsync();
        }

        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects
                .Include(s => s.Teacher)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<Subject> CreateAsync(Subject subjectModel)
        {
            await _context.Subjects.AddAsync(subjectModel);
            await _context.SaveChangesAsync();
            return subjectModel;
        }

        public async Task<Subject?> UpdateAsync(int id, SubjectRequestDto subjectDto)
        {
            var existingSubject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (existingSubject == null)
            {
                return null;
            }

            existingSubject.Title = subjectDto.Title;
            existingSubject.Code = subjectDto.Code;
            existingSubject.CreditHours = subjectDto.CreditHours;
            existingSubject.TeacherId = subjectDto.TeacherId;

            await _context.SaveChangesAsync();
            return existingSubject;
        }

        public async Task<Subject?> DeleteAsync(int id)
        {
            var subjectModel = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
            if (subjectModel == null)
            {
                return null;
            }

            subjectModel.IsDeleted = true;
            await _context.SaveChangesAsync();
            return subjectModel;
        }

        public async Task<bool> SubjectExistsAsync(int id)
        {
            return await _context.Subjects.AnyAsync(s => s.Id == id && !s.IsDeleted);
        }
    }
}