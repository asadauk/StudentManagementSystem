using StudentManagementSystem.Dto;

namespace StudentManagementSystem.Interfaces
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetStudentAttendance(int studentId);
        Task<AttendanceDto> MarkAttendance(CreateAttendanceDto dto);
        Task<AttendancePercentageDto> GetAttendancePercentageAsync(int studentId);
        Task<MonthlyAttendanceReportDto> GetMonthlyAttendanceReportAsync(int studentId, int month, int year);
        Task<bool> DeleteAsync(int id);
    }
}
