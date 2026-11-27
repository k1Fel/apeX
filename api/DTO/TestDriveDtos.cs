using System.ComponentModel.DataAnnotations;
using api.Enums;

namespace api.DTO
{
    public class TestDriveRequestDto
    {
        [Required] public int CarId { get; set; }
        [Required] public int CustomerId { get; set; }
        [Required] public int EmployeeId { get; set; }
        [Required] public DateTime ScheduledAt { get; set; }
        [StringLength(500)] public string? Comment { get; set; }
    }

    // Запис клієнта на тест-драйв (клієнт визначається з токена, менеджер — автоматично)
    public class BookTestDriveDto
    {
        [Required] public int CarId { get; set; }
        [Required] public DateTime ScheduledAt { get; set; }
        [StringLength(500)] public string? Comment { get; set; }
    }

    public class UpdateTestDriveStatusDto
    {
        [EnumDataType(typeof(TestDriveStatus))] public TestDriveStatus Status { get; set; }
        [StringLength(500)] public string? Comment { get; set; }
    }

    public record TestDriveResponseDto(
        int Id, DateTime ScheduledAt, TestDriveStatus Status, string? Comment,
        int CarId, string CarTitle,
        int CustomerId, string CustomerName, string CustomerPhone,
        int EmployeeId, string EmployeeName);
}
