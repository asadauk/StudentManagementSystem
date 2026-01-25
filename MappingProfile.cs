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
                CreateMap<Course, CourseDto>();
                CreateMap<CreateCourseDto, Course>();
                CreateMap<UpdateCourseDto, Course>();
            //attendance mappings
            CreateMap<Attendance, AttendanceDto>()
               .ForMember(dest => dest.StudentName,
                          opt => opt.MapFrom(src => src.Student.Name));

            // CreateAttendanceDto -> Attendance
            CreateMap<CreateAttendanceDto, Attendance>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
                .ForMember(dest => dest.IsPresent, opt => opt.MapFrom(src => src.IsPresent));

            // Attendance -> AttendancePercentageDto
            CreateMap<Attendance, AttendancePercentageDto>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.TotalDays, opt => opt.Ignore())
                .ForMember(dest => dest.PresentDays, opt => opt.Ignore())
                .ForMember(dest => dest.Percentage, opt => opt.Ignore());

            // Attendance -> MonthlyAttendanceReportDto.Record (AttendanceDto already used)
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.Name));

        }
        }
    }
