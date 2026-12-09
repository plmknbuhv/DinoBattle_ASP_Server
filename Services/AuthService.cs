using GameServer.Data;
using GameServer.DTO;
using GameServer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Services;

public class AuthService
{
    private readonly AppDbContext _db;                       // DB 데이터를 조회하고 저장하는 DB 컨텍스트 객체
    private readonly IPasswordHasher<User> _passwordHasher;  // 해시 비밀번호 만들고 검증하는 객체

    public AuthService(AppDbContext db, IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    /// <summary>
    /// 회원가입 요청 함수
    /// </summary>
    public async Task<UserResponse?> RegisterAsync(RegisterRequest request)
    {
        // 1) 아이디 중복검사
        bool exists = await _db.Users.AnyAsync(u => u.Username == request.Username);
        if (exists)
            return null;

        // 2) User 엔티티 생성
        User user = new User
        {
            Username = request.Username,
            Nickname = request.Nickname,
            //점수와 계정생성시간은 엔티티 기본값으로 사용.
        };

        // 3) 비밀번호 해싱
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        // 4) 실질적 DB에 저장
        _db.Users.Add(user);           //Entity를 넣으면 EfCore가 자동으로 SQL을 만들어서 Insert해줌.
        await _db.SaveChangesAsync();  //Insert SQL 실행

        // 5) UserResponse로 변환 후 반환
        return UserResponse.FromEntity(user);
    }
}
