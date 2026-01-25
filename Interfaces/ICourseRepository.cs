using StudentManagementSystem.Models;

namespace StudentManagementSystem.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course> CreateAsync(Course course);
        Task<Course?> UpdateAsync(int id, Course course);
        Task<bool> DeleteAsync(int id);

        Task<bool> CodeExistsAsync(string code);
        Task<bool> CodeExistsForOtherCourseAsync(int id, string code);
    }
}
