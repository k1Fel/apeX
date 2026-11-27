using api.Enums;

namespace api.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal FinalPrice { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        public Car? Car { get; set; }
        public Customer? Customer { get; set; }
        public Employee? Employee { get; set; }
    }
}
