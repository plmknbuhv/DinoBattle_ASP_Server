using GameServer.Data;
using GameServer.DTO.Auth;
using GameServer.Entities;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Services;

public class AuthService
{
    private readonly AppDbContext _db;                       // DB 데이터를 조회하고 저장하는 DB 컨텍스트 객체
    private readonly string _googleClientId;

    public AuthService(
        AppDbContext db, 
        IConfiguration configuration)
    {
        _db = db;

        _googleClientId = configuration["Google:ClientId"]
        ?? throw new InvalidOperationException("Google Client ID가 설정되지 않았습니다.");
    }

    /// <summary>
    /// 구글 로그인 요청 함수
    /// </summary>
    public async Task<User?> GoogleLoginAsync(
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

            User? user = await _db.Users
            .FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);

            if (user is null)
            {
                user = new User
                {
                    GoogleId = payload.Subject,
                    Nickname = "Player"
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }

            // 검증에 성공한 사용자 정보 반환
            return user;
        }
        catch (InvalidJwtException)
        {
            // 유효하지 않은 토큰이라면 null 반환
            return null;
        }
    }
}
