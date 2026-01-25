using AutoMapper;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public class AttendanceService : IAttendanceService
    {
            private readonly IAttendanceRepository _repository;
            private readonly IMapper _mapper;

            public AttendanceService(
                IAttendanceRepository repository,
                IMapper mapper)
            {
                _repository = repository;
                _mapper = mapper;
            }

            public async Task<IEnumerable<AttendanceDto>> GetStudentAttendance(int studentId)
            {
                var attendance = await _repository.GetByStudentAsync(studentId);
                return _mapper.Map<IEnumerable<AttendanceDto>>(attendance);
            }

            public async Task<AttendanceDto> MarkAttendance(CreateAttendanceDto dto)
            {
            if (await _repository.AttendanceExistsAsync(dto.StudentId, dto.Date))
            {
                throw new BadRequestException(
                    "Attendance already marked for this student on this date.");
            }

            var attendance = _mapper.Map<Attendance>(dto);
            var result = await _repository.CreateAsync(attendance);
            return _mapper.Map<AttendanceDto>(result);
            
            }
        public async Task<AttendancePercentageDto> GetAttendancePercentageAsync(int studentId)
        {
            var totalDays = await _repository.GetTotalDaysAsync(studentId);

            if (totalDays == 0)
            {
                return new AttendancePercentageDto
                {
                    StudentId = studentId,
                    TotalDays = 0,
                    PresentDays = 0,
                    Percentage = 0
                };
            }

            var presentDays = await _repository.GetPresentDaysAsync(studentId);

            double percentage = Math.Round(
                (double)presentDays / totalDays * 100, 2);

            return new AttendancePercentageDto
            {
                StudentId = studentId,
                TotalDays = totalDays,
                PresentDays = presentDays,
                Percentage = percentage
            };
        }
        public async Task<MonthlyAttendanceReportDto> GetMonthlyAttendanceReportAsync(int studentId, int month, int year)
        {
            var records = await _repository.GetAttendanceByMonthAsync(studentId, month, year);

            int totalDays = records.Count();
            int presentDays = records.Count(a => a.IsPresent);
            double percentage = totalDays == 0 ? 0 : Math.Round((double)presentDays / totalDays * 100, 2);

            var report = new MonthlyAttendanceReportDto
            {
                StudentId = studentId,
                StudentName = records.FirstOrDefault()?.Student.Name ?? "Unknown",
                Month = month,
                Year = year,
                TotalDays = totalDays,
                PresentDays = presentDays,
                Percentage = percentage,
                Records = _mapper.Map<List<AttendanceDto>>(records)
            };

            return report;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            // Check if attendance exists
            var existing = await _repository.GetByStudentAsync(id);
            if (existing == null)
                return false;

            // Delete attendance
            return await _repository.DeleteAsync(id);
        }
    }
}

