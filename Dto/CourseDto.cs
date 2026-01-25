using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Dto
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int CreditHours { get; set; }
    }
    public class CreateCourseDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Range(1, 10)]
        public int CreditHours { get; set; }
    }
    public class UpdateCourseDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Range(1, 10)]
        public int CreditHours { get; set; }
    }
   
      
    }



