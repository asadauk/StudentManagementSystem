using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
            private readonly IStudentService _studentService;
            private readonly ILogger<StudentsController> _logger;

            public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
            {
                _studentService = studentService;
                _logger = logger;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
            {
                var students = await _studentService.GetAllStudentsAsync();
                return Ok(students);
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<StudentDto>> GetStudent(int id)
            {
                var student = await _studentService.GetStudentByIdAsync(id);

                if (student == null)
                {
                    _logger.LogWarning("Student with ID {StudentId} not found", id);
                    return NotFound();
                }

                return Ok(student);
            }

            [HttpPost]
            public async Task<ActionResult<StudentDto>> CreateStudent(CreateStudentDto createStudentDto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                try
                {
                    var studentDto = await _studentService.CreateStudentAsync(createStudentDto);
                    return CreatedAtAction(nameof(GetStudent), new { id = studentDto.Id }, studentDto);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating student");
                    return StatusCode(500, "An error occurred while creating the student.");
                }
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto updateStudentDto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                try
                {
                    var updatedStudent = await _studentService.UpdateStudentAsync(id, updateStudentDto);

                    if (updatedStudent == null)
                    {
                        return NotFound();
                    }

                    return Ok(updatedStudent);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating student with ID {StudentId}", id);
                    return StatusCode(500, "An error occurred while updating the student.");
                }
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteStudent(int id)
            {
                var result = await _studentService.DeleteStudentAsync(id);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
        }
    }


