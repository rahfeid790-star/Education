using Education.Models;
using Education.Models.DTOs;

namespace Education.Interfaces
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetAllAsync();
        Task<Subject?> GetByIdAsync(int id);
        Task<Subject> CreateAsync(Subject subjectModel);
        Task<Subject?> UpdateAsync(int id, SubjectRequestDto subjectDto);
        Task<Subject?> DeleteAsync(int id);
        Task<bool> SubjectExistsAsync(int id);
    }
}