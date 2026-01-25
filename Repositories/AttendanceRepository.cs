using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
            private readonly AppDbContext _context;

            public AttendanceRepository(AppDbContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Attendance>> GetByStudentAsync(int studentId)
            {
                return await _context.Attendances
                    .Include(a => a.Student)
                    .Where(a => a.StudentId == studentId)
                    .ToListAsync();
            }

            public async Task<Attendance> CreateAsync(Attendance attendance)
            {
                _context.Attendances.Add(attendance);
                await _context.SaveChangesAsync();
                return attendance;
            }

        public async Task<bool> AttendanceExistsAsync(int studentId, DateTime date)
        {
         
            return await _context.Attendances.AnyAsync(a =>
                a.StudentId == studentId &&
                a.Date.Date == date.Date);
    }
        public async Task<int> GetTotalDaysAsync(int studentId)
        {
            return await _context.Attendances
                .CountAsync(a => a.StudentId == studentId);
        }

        public async Task<int> GetPresentDaysAsync(int studentId)
        {
            return await _context.Attendances
                .CountAsync(a => a.StudentId == studentId && a.IsPresent);
        }
        public async Task<IEnumerable<Attendance>> GetAttendanceByMonthAsync(int studentId, int month, int year)
        {
            return await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.StudentId == studentId
                         && a.Date.Month == month
                         && a.Date.Year == year)
                .OrderBy(a => a.Date)
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null) return false;

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

