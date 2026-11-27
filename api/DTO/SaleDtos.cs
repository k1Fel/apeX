using System.ComponentModel.DataAnnotations;
using api.Enums;

namespace api.DTO
{
    public class CreateSaleDto
    {
        [Required] public int CarId { get; set; }
        [Required] public int CustomerId { get; set; }
        [Required] public int EmployeeId { get; set; }
        // null → береться поточна ціна авто
        [Range(1, 100_000_000)] public decimal? FinalPrice { get; set; }
        [EnumDataType(typeof(PaymentMethod))] public PaymentMethod PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
    }

    public class UpdateSaleDto
    {
        [Required] public int EmployeeId { get; set; }
        [Range(1, 100_000_000)] public decimal FinalPrice { get; set; }
        [EnumDataType(typeof(PaymentMethod))] public PaymentMethod PaymentMethod { get; set; }
        [Required] public DateTime SaleDate { get; set; }
    }

    public record SaleResponseDto(
        int Id, DateTime SaleDate, decimal FinalPrice, PaymentMethod PaymentMethod,
        int CarId, string CarTitle, string Vin,
        int CustomerId, string CustomerName,
        int EmployeeId, string EmployeeName);
}
