using System.ComponentModel.DataAnnotations;

namespace api.DTO
{
    public class CustomerRequestDto
    {
        [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, Phone, StringLength(20)] public string Phone { get; set; } = string.Empty;
        [EmailAddress, StringLength(100)] public string? Email { get; set; }
    }

    public record CustomerResponseDto(int Id, string FullName, string Phone, string? Email, int? AccountId, int PurchasesCount);

    public class EmployeeRequestDto
    {
        [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, StringLength(50)] public string Position { get; set; } = string.Empty;
        [Required, Phone, StringLength(20)] public string Phone { get; set; } = string.Empty;
        [Required] public DateTime HireDate { get; set; }
        public int? AccountId { get; set; }
    }

    public record EmployeeResponseDto(int Id, string FullName, string Position, string Phone, DateTime HireDate, int? AccountId);
}
