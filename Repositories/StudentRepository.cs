using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using StudentManagementSystem.Data;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
            private readonly AppDbContext _context;
            private readonly ILogger<StudentRepository> _logger;

            public StudentRepository(AppDbContext context, ILogger<StudentRepository> logger)
            {
                _context = context;
                _logger = logger;
            }

            public async Task<IEnumerable<Student>> GetAllAsync()
            {
                return await _context.Students.OrderBy(s => s.Name).ToListAsync();
            }

            public async Task<Student?> GetByIdAsync(int id)
            {
                return await _context.Students.FindAsync(id);
            }

            public async Task<Student> CreateAsync(Student student)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return student;
            }

            public async Task<Student?> UpdateAsync(int id, Student student)
            {
                var existingStudent = await _context.Students.FindAsync(id);
                if (existingStudent == null)
            {
                return null;
            }

                existingStudent.Name = student.Name;
                existingStudent.Email = student.Email;
                existingStudent.Department = student.Department;
                existingStudent.EnrollmentYear = student.EnrollmentYear;
                existingStudent.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return existingStudent;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var student = await _context.Students.FindAsync(id);
                if (student == null) return false;

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                return true;
            }

            public async Task<bool> EmailExistsAsync(string email)
            {
                return await _context.Students.AnyAsync(s => s.Email == email);
            }

            public async Task<bool> EmailExistsForOtherStudentAsync(int id, string email)
            {
                return await _context.Students.AnyAsync(s => s.Email == email && s.Id != id);
            }
        }
    }

