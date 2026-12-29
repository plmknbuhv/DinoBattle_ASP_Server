using System.ComponentModel.DataAnnotations;

namespace GameServer.Entities;

public class User
{
    /// <summary>기본키(PK). 자동 증가. DB 내부 식별용.</summary>
    public int Id { get; set; }

    /// <summary>구글 로그인 계정 아이디.</summary>
    [Required]
    [MaxLength(255)]
    public string GoogleId { get; set; } = null!;

    /// <summary>화면에 표시되는 이름(닉네임).</summary>
    [Required]
    [MaxLength(50)]
    public string Nickname { get; set; } = null!;

    /// <summary>보유 점수</summary>
    public long Score { get; set; }

    /// <summary>계정 생성 시각.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}