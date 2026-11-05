using Education.Models;
using Education.Models.DTOs;

namespace Education.Interfaces
{
    public interface ISchoolRepository
    {
        Task<List<School>> GetAllAsync();
        Task<School?> GetByIdAsync(int id);
        Task<School> CreateAsync(School schoolModel);
        Task<School?> UpdateAsync(int id, SchoolRequestDto schoolDto);
        Task<School?> DeleteAsync(int id);
        Task<bool> SchoolExistsAsync(int id);
    }
}
