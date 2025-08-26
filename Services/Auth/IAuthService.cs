using CoreApi.DTOs;
using CoreApi.Models;

namespace CoreApi.Services.Auth;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
