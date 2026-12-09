using System.ComponentModel.DataAnnotations;

namespace GameServer.DTO;

/// <summary>
/// 회원가입 요청 DTO
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "아이디는 필수입니다")]
    [StringLength(15, MinimumLength = 3, ErrorMessage = "아이디는 3자 이상 15자 이하로 입력해야 합니다")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "닉네임은 필수입니다")]
    [StringLength(10, MinimumLength = 2, ErrorMessage = "닉네임은 2자 이상 10자 이하로 입력해야 합니다")]
    public string Nickname { get; set; } = null!;

    [Required(ErrorMessage = "비밀번호는 필수입니다")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "비밀번호는 6자 이상 20자 이하로 입력해야 합니다")]
    public string Password { get; set; } = null!;
}