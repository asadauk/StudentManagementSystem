using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Dto
{
    public class StudentDto
    {
    
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Department { get; set; } = string.Empty;
            public int EnrollmentYear { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public class CreateStudentDto
        {
            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Department { get; set; } = string.Empty;

            [Required]
            [Range(2000, 2030)]
            public int EnrollmentYear { get; set; }
        }

        public class UpdateStudentDto
        {
            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Department { get; set; } = string.Empty;

            [Required]
            [Range(2000, 2030)]
            public int EnrollmentYear { get; set; }
        }
    }

