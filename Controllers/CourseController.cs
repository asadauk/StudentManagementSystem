using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : Controller
    {
            private readonly ICourseService _courseService;
            private readonly ILogger<CourseController> _logger;

            public CourseController(ICourseService courseService, ILogger<CourseController> logger)
            {
                _courseService = courseService;
                _logger = logger;
            }

            // =========================
            // GET: api/course
            // =========================
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var courses = await _courseService.GetAllCoursesAsync();
                return Ok(courses);
            }

            // =========================
            // GET: api/course/5
            // =========================
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course == null)
                    return NotFound(new { message = "Course not found" });

                return Ok(course);
            }

            // =========================
            // POST: api/course
            // =========================
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateCourseDto createDto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var created = await _courseService.CreateCourseAsync(createDto);
                    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            // =========================
            // PUT: api/course/5
            // =========================
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto updateDto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var updated = await _courseService.UpdateCourseAsync(id, updateDto);
                    if (updated == null)
                        return NotFound(new { message = "Course not found" });

                    return Ok(updated);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            // =========================
            // DELETE: api/course/5
            // =========================
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var deleted = await _courseService.DeleteCourseAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Course not found" });

                return NoContent();
            }
        }
    }

