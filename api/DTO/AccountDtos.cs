using System.ComponentModel.DataAnnotations;

namespace api.DTO
{
    public class RegisterDto
    {
        [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = string.Empty;
        [Required, StringLength(100, MinimumLength = 6)] public string Password { get; set; } = string.Empty;
        [Required, StringLength(50, MinimumLength = 3)] public string UserName { get; set; } = string.Empty;
        // Дані клієнта — при реєстрації створюється запис Customer
        [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, Phone, StringLength(20)] public string Phone { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
    }

    public class RefreshRequestDto
    {
        [Required] public string RefreshToken { get; set; } = string.Empty;
    }

    public class UpdateRoleDto
    {
        [Required, RegularExpression("^(admin|manager|customer)$", ErrorMessage = "Дозволено: admin, manager, customer")]
        public string Role { get; set; } = string.Empty;
    }

    public record AccountResponseDto(int Id, string UserName, string Email, string Role);

    public record AuthResponseDto(string Token, string RefreshToken, AccountResponseDto Account);

    public record TokenPairDto(string Token, string RefreshToken);
}
