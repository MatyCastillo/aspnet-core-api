using CoreApi.DTOs;
using CoreApi.Models;

namespace CoreApi.Services.Jwt;

public interface IJwtService
{
    AuthResponseDto GenerateToken(User user);
}
