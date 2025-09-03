using AutoMapper;
using StudentManagementSystem.Models;
using StudentManagementSystem.Dto;

namespace StudentManagementSystem
{
    public class MappingProfile : Profile
    {
            public MappingProfile()
            {
                CreateMap<Student, StudentDto>();
                CreateMap<CreateStudentDto, Student>();
                CreateMap<UpdateStudentDto, Student>();
            }
        }
    }
