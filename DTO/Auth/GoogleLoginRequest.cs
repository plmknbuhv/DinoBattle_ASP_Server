using System.ComponentModel.DataAnnotations;

namespace GameServer.DTO.Auth;

public class GoogleLoginRequest
{
    [Required(ErrorMessage = "Google ID Token은 필수입니다.")]
    public string IdToken { get; set; } = null!;
}