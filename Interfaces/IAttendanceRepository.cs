using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<bool> AttendanceExistsAsync(int studentId, DateTime date);
        Task<IEnumerable<Attendance>> GetByStudentAsync(int studentId);
        Task<Attendance> CreateAsync(Attendance attendance);
        Task<int> GetTotalDaysAsync(int studentId);
        Task<int> GetPresentDaysAsync(int studentId);
        Task<IEnumerable<Attendance>> GetAttendanceByMonthAsync(int studentId, int month, int year);
        Task<bool> DeleteAsync(int id);

    }
}
