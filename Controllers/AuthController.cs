using GameServer.DTO;
using GameServer.DTO.Auth;
using GameServer.Entities;
using GameServer.Services;
using Google.Apis.Auth;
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

    [HttpPost("googleLogin")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
    {
        Console.WriteLine("구글 로그인 요청 수신 성공");
        
        User? result = await _authService.GoogleLoginAsync(request);

        if (result is null)
        {
            Console.WriteLine("구글 토큰 검증 실패");
         
            // HTTP 401 응답을 반환하고, 오류 메시지를 본문에 JSON으로 담는다
            return Unauthorized(new { message = "구글 인증에 실패했습니다." });
        }

        Console.WriteLine($"로그인 성공 User ID : {result.Id}");

        // HTTP 200 응답으로 생성된 사용자 정보를 반환
        return Ok(UserResponse.FromEntity(result));
    }
}