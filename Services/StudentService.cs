using AutoMapper;
using StudentManagementSystem.Models;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
            private readonly IStudentRepository _studentRepository;
            private readonly IMapper _mapper;
            private readonly ILogger<StudentService> _logger;

            public StudentService(IStudentRepository studentRepository, IMapper mapper, ILogger<StudentService> logger)
            {
                _studentRepository = studentRepository;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
            {
                var students = await _studentRepository.GetAllAsync();
                return _mapper.Map<IEnumerable<StudentDto>>(students);
            }

            public async Task<StudentDto?> GetStudentByIdAsync(int id)
            {
                var student = await _studentRepository.GetByIdAsync(id);
                return student == null ? null : _mapper.Map<StudentDto>(student);
            }

            public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
            {
                // Check if email already exists
                if (await _studentRepository.EmailExistsAsync(createStudentDto.Email))
                {
                    throw new ArgumentException("Email already exists for another student.");
                }

                var student = _mapper.Map<Student>(createStudentDto);
                var createdStudent = await _studentRepository.CreateAsync(student);
                return _mapper.Map<StudentDto>(createdStudent);
            }

            public async Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
            {
                // Check if email exists for another student
                if (await _studentRepository.EmailExistsForOtherStudentAsync(id, updateStudentDto.Email))
                {
                    throw new ArgumentException("Email already exists for another student.");
                }

                var student = _mapper.Map<Student>(updateStudentDto);
                var updatedStudent = await _studentRepository.UpdateAsync(id, student);
                return updatedStudent == null ? null : _mapper.Map<StudentDto>(updatedStudent);
            }

            public async Task<bool> DeleteStudentAsync(int id)
            {
                return await _studentRepository.DeleteAsync(id);
            }
        }
    }


