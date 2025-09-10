using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
            private readonly IAuthService _authService;
            private readonly ILogger<AuthController> _logger;

            public AuthController(IAuthService authService, ILogger<AuthController> logger)
            {
                _authService = authService;
                _logger = logger;
            }

            [HttpPost("register")]
            public async Task<ActionResult<AuthResponseDto>> Register(RegisterRequestDto request)
            {
                // Validate the request model
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                try
                {
                    var result = await _authService.RegisterAsync(request);

                    if (!result.Success)
                    {
                        // Return specific error messages for duplicate username/email
                        return BadRequest(new { message = result.Message });
                    }

                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during user registration for username: {Username}", request.Username);
                    return StatusCode(500, new { message = "An unexpected error occurred during registration." });
                }
            }

            [HttpPost("login")]
            public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto request)
            {
                // Validate the request model
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                try
                {
                    var result = await _authService.LoginAsync(request);

                    if (!result.Success)
                    {
                        // Return appropriate error messages for invalid credentials
                        return Unauthorized(new { message = result.Message });
                    }

                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during user login for username: {Username}", request.Username);
                    return StatusCode(500, new { message = "An unexpected error occurred during login." });
                }
            }

            [HttpGet("test")]
            public IActionResult Test()
            {
                return Ok(new { message = "Auth controller is working!" });
            }
        }
    }

