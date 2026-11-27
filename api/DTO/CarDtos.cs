using System.ComponentModel.DataAnnotations;
using api.Enums;

namespace api.DTO
{
    public class CarRequestDto
    {
        [Required] public int CarModelId { get; set; }
        [Required, StringLength(17, MinimumLength = 17, ErrorMessage = "VIN має містити 17 символів")]
        public string Vin { get; set; } = string.Empty;
        [Range(1990, 2100)] public int Year { get; set; }
        [Required, StringLength(30)] public string Color { get; set; } = string.Empty;
        [EnumDataType(typeof(EngineType))] public EngineType EngineType { get; set; }
        [Range(0.1, 10)] public decimal? EngineVolume { get; set; }
        [EnumDataType(typeof(Transmission))] public Transmission Transmission { get; set; }
        [Range(0, 2_000_000)] public int Mileage { get; set; }
        [Range(1, 100_000_000)] public decimal Price { get; set; }
        [EnumDataType(typeof(CarStatus))] public CarStatus Status { get; set; } = CarStatus.Available;
        public DateTime? ArrivalDate { get; set; }
        [StringLength(500), Url] public string? ImageUrl { get; set; }
    }

    public class CarFilterDto
    {
        public int? BrandId { get; set; }
        public int? CarModelId { get; set; }
        public BodyType? BodyType { get; set; }
        public EngineType? EngineType { get; set; }
        public Transmission? Transmission { get; set; }
        public CarStatus? Status { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public int? MaxMileage { get; set; }
        public string? Search { get; set; }      // марка / модель / VIN / колір
        public string SortBy { get; set; } = "arrival"; // price | year | mileage | arrival
        public bool Desc { get; set; } = true;
        [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
        [Range(1, 100)] public int PageSize { get; set; } = 20;
    }

    public record CarResponseDto(
        int Id, int CarModelId, string Brand, string Model, BodyType BodyType,
        string Vin, int Year, string Color, EngineType EngineType, decimal? EngineVolume,
        Transmission Transmission, int Mileage, decimal Price, CarStatus Status,
        DateTime ArrivalDate, string? ImageUrl);
}
