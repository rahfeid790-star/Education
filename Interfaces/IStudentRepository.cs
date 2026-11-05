using Education.Models;
using Education.Models.DTOs;

namespace Education.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student> CreateAsync(Student studentModel);
        Task<Student?> UpdateAsync(int id, StudentRequestDto studentDto);
        Task<Student?> DeleteAsync(int id);
        Task<bool> StudentExistsAsync(int id);
    }
}