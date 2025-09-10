using StudentManagementSystem.Dto;

namespace StudentManagementSystem.Interfaces
{
    public interface IAuthService
    {
   
            Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
            Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        }
    }

