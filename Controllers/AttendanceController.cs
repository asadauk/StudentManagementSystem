using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : Controller
    {
            private readonly IAttendanceService _attendanceService;
            private readonly ILogger<AttendanceController> _logger;

            public AttendanceController(
                IAttendanceService attendanceService,
                ILogger<AttendanceController> logger)
            {
                _attendanceService = attendanceService;
                _logger = logger;
            }

        // =========================
        // Get all attendance of a student
        // =========================

        [Authorize] // Any authenticated user
        [HttpGet("student/{studentId}")]
            public async Task<IActionResult> GetStudentAttendance(int studentId)
            {
                var records = await _attendanceService.GetStudentAttendance(studentId);
                return Ok(records);
            }

        // =========================
        // Mark attendance
        // =========================
        [HttpPost("mark")]
        [Authorize(Roles = "Admin,Teacher")]
        [HttpPost]
            public async Task<IActionResult> MarkAttendance([FromBody] CreateAttendanceDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var record = await _attendanceService.MarkAttendance(dto);
                    return CreatedAtAction(nameof(GetStudentAttendance),
                        new { studentId = record.StudentId }, record);
                }
                catch (BadRequestException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            // =========================
            // Delete attendance by id
            // =========================
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteAttendance(int id)
            {
                var deleted = await _attendanceService.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Attendance not found" });

                return NoContent();
            }

            // =========================
            // Monthly Attendance Report
            // =========================
            [HttpGet("monthly-report/{studentId}")]
            public async Task<IActionResult> GetMonthlyReport(
                int studentId,
                [FromQuery] int month,
                [FromQuery] int year)
            {
                var report = await _attendanceService.GetMonthlyAttendanceReportAsync(studentId, month, year);
                return Ok(report);
            }

            // =========================
            // Attendance Percentage
            // =========================
            [HttpGet("percentage/{studentId}")]
            public async Task<IActionResult> GetAttendancePercentage(int studentId)
            {
                var percentage = await _attendanceService.GetAttendancePercentageAsync(studentId);
                return Ok(percentage);
            }
        }
    }

