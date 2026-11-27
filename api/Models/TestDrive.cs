using api.Enums;

namespace api.Models
{
    public class TestDrive
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public TestDriveStatus Status { get; set; } = TestDriveStatus.Planned;
        public string? Comment { get; set; }

        public Car? Car { get; set; }
        public Customer? Customer { get; set; }
        public Employee? Employee { get; set; }
    }
}
