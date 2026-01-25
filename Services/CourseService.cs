using AutoMapper;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            var courses = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            var course = await _repository.GetByIdAsync(id);
            return course == null ? null : _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto)
        {
            if (await _repository.CodeExistsAsync(dto.Code))
                throw new BadRequestException("Course code already exists");

            var course = _mapper.Map<Course>(dto);
            var created = await _repository.CreateAsync(course);
            return _mapper.Map<CourseDto>(created);
        }

        public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto dto)
        {
            if (await _repository.CodeExistsForOtherCourseAsync(id, dto.Code))
                throw new BadRequestException("Course code already exists");

            var course = _mapper.Map<Course>(dto);
            var updated = await _repository.UpdateAsync(id, course);
            return updated == null ? null : _mapper.Map<CourseDto>(updated);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}

