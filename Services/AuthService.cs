using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Dto;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public class AuthService : IAuthService
    {

            private readonly AppDbContext _context;
            private readonly JwtService _jwtService;

            public AuthService(AppDbContext context, JwtService jwtService)
            {
                _context = context;
                _jwtService = jwtService;
            }

            public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
            {
                // Check if username already exists
                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    return new AuthResponseDto { Success = false, Message = "Username already exists" };
                }

                // Check if email already exists
                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return new AuthResponseDto { Success = false, Message = "Email already exists" };
                }

                // Validate role
                if (request.Role != "Admin" && request.Role != "NormalUser")
                {
                    return new AuthResponseDto { Success = false, Message = "Invalid role. Must be 'Admin' or 'NormalUser'" };
                }

                // Create new user - Map DTO to Model
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = PasswordHelper.HashPassword(request.Password),
                    Role = request.Role,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var token = _jwtService.GenerateJwtToken(user);

                // Map Model to Response DTO
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Registration successful",
                    Token = token,
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role
                    }
                };
            }

            public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

                if (user == null)
                {
                    return new AuthResponseDto { Success = false, Message = "Invalid username or password" };
                }

                if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
                {
                    return new AuthResponseDto { Success = false, Message = "Invalid password" };
                }

                // Update last login
                user.LastLogin = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                var token = _jwtService.GenerateJwtToken(user);

                // Map Model to Response DTO
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Login successful",
                    Token = token,
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role
                    }
                };
            }
        }
    }



