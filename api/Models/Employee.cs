namespace api.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public int? AccountId { get; set; }

        public Account? Account { get; set; }
        public List<Sale> Sales { get; set; } = new();
        public List<TestDrive> TestDrives { get; set; } = new();
    }
}
