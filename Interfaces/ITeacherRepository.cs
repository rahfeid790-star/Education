using Education.Models;
using Education.Models.DTOs;

namespace Education.Interfaces
{
    public interface ITeacherRepository
    {
        Task<List<Teacher>> GetAllAsync();
        Task<Teacher?> GetByIdAsync(int id);
        Task<Teacher> CreateAsync(Teacher teacherModel);
        Task<Teacher?> UpdateAsync(int id, TeacherRequestDto teacherDto);
        Task<Teacher?> DeleteAsync(int id);
        Task<bool> TeacherExistsAsync(int id);
    }
}