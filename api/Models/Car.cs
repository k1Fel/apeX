using api.Enums;

namespace api.Models
{
    public class Car
    {
        public int Id { get; set; }
        public int CarModelId { get; set; }
        public string Vin { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public EngineType EngineType { get; set; }
        public decimal? EngineVolume { get; set; } // л, null для електро
        public Transmission Transmission { get; set; }
        public int Mileage { get; set; }           // км
        public decimal Price { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;
        public DateTime ArrivalDate { get; set; } = DateTime.Now;
        public string? ImageUrl { get; set; }

        public CarModel? CarModel { get; set; }
        public Sale? Sale { get; set; }
        public List<TestDrive> TestDrives { get; set; } = new();
    }
}
