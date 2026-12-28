using GameServer.Data;
using GameServer.DTO;
using GameServer.DTO.Auth;
using GameServer.Entities;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Services;

public class AuthService
{
    private readonly AppDbContext _db;                       // DB 데이터를 조회하고 저장하는 DB 컨텍스트 객체
    private readonly IPasswordHasher<User> _passwordHasher;  // 해시 비밀번호 만들고 검증하는 객체
    private readonly string _googleClientId;

    public AuthService(
        AppDbContext db, 
        IPasswordHasher<User> passwordHasher, 
        IConfiguration configuration)
    {
        _db = db;
        _passwordHasher = passwordHasher;

        _googleClientId = configuration["Google:ClientId"]
        ?? throw new InvalidOperationException("Google Client ID가 설정되지 않았습니다.");
    }

    /// <summary>
    /// 구글 로그인 요청 함수
    /// </summary>
    public async Task<GoogleJsonWebSignature.Payload?> GoogleLoginAsync(
    GoogleLoginRequest request)
    {
        try
        {
            // Google ID Token 검증 조건 설정
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _googleClientId }
            };

            // Google ID Token 검증
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                request.IdToken, settings);

            // 검증에 성공한 사용자 정보 반환
            return payload;
        }
        catch (InvalidJwtException)
        {
            // 유효하지 않은 토큰이라면 null 반환
            return null;
        }
    }
}
