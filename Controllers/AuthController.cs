using GameServer.DTO;
using GameServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameServer.Controllers;
/// <summary>
/// 임시 테스트 인증 컨트롤러
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : Controller
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        UserResponse? result = await _authService.RegisterAsync(request);

        if (result is null)
        {
            // HTTP 409 응답을 반환하고, 오류 메시지를 본문에 JSON으로 담는다.
            return Conflict(new { message = "이미 사용중인 아이디입니다." });
        }

        // HTTP 201 응답으로 생성된 사용자 정보를 반환하고,
        // Location 헤더에 새 사용자 리소스의 주소를 담는다.
        return Created($"/api/users/{result.Id}", result);
    }
}