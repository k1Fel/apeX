using api.DTO;
using api.Models;

namespace api.Mappers
{
    // Перед мапінгом навігаційні властивості мають бути завантажені через Include
    public static class AccountMapper
    {
        public static AccountResponseDto ToDto(this Account a) => new(a.Id, a.UserName, a.Email, a.Role);
    }

    public static class BrandMapper
    {
        public static BrandResponseDto ToDto(this Brand b) => new(b.Id, b.Name, b.Country, b.Models.Count);
        public static void Apply(this Brand b, BrandRequestDto dto)
        {
            b.Name = dto.Name.Trim();
            b.Country = dto.Country.Trim();
        }
    }

    public static class CarModelMapper
    {
        public static CarModelResponseDto ToDto(this CarModel m) =>
            new(m.Id, m.BrandId, m.Brand?.Name ?? "", m.Name, m.BodyType);
        public static void Apply(this CarModel m, CarModelRequestDto dto)
        {
            m.BrandId = dto.BrandId;
            m.Name = dto.Name.Trim();
            m.BodyType = dto.BodyType;
        }
    }

    public static class CarMapper
    {
        public static string Title(this Car c) =>
            $"{c.CarModel?.Brand?.Name} {c.CarModel?.Name} {c.Year}".Trim();

        public static CarResponseDto ToDto(this Car c) => new(
            c.Id, c.CarModelId, c.CarModel?.Brand?.Name ?? "", c.CarModel?.Name ?? "",
            c.CarModel?.BodyType ?? default, c.Vin, c.Year, c.Color, c.EngineType, c.EngineVolume,
            c.Transmission, c.Mileage, c.Price, c.Status, c.ArrivalDate, c.ImageUrl);

        public static void Apply(this Car c, CarRequestDto dto)
        {
            c.CarModelId = dto.CarModelId;
            c.Vin = dto.Vin.Trim().ToUpperInvariant();
            c.Year = dto.Year;
            c.Color = dto.Color.Trim();
            c.EngineType = dto.EngineType;
            c.EngineVolume = dto.EngineType == Enums.EngineType.Electric ? null : dto.EngineVolume;
            c.Transmission = dto.Transmission;
            c.Mileage = dto.Mileage;
            c.Price = dto.Price;
            c.Status = dto.Status;
            c.ArrivalDate = dto.ArrivalDate ?? c.ArrivalDate;
            c.ImageUrl = dto.ImageUrl;
        }
    }

    public static class CustomerMapper
    {
        public static CustomerResponseDto ToDto(this Customer c) =>
            new(c.Id, c.FullName, c.Phone, c.Email, c.AccountId, c.Sales.Count);
        public static void Apply(this Customer c, CustomerRequestDto dto)
        {
            c.FullName = dto.FullName.Trim();
            c.Phone = dto.Phone.Trim();
            c.Email = dto.Email?.Trim();
        }
    }

    public static class EmployeeMapper
    {
        public static EmployeeResponseDto ToDto(this Employee e) =>
            new(e.Id, e.FullName, e.Position, e.Phone, e.HireDate, e.AccountId);
        public static void Apply(this Employee e, EmployeeRequestDto dto)
        {
            e.FullName = dto.FullName.Trim();
            e.Position = dto.Position.Trim();
            e.Phone = dto.Phone.Trim();
            e.HireDate = dto.HireDate.Date;
            e.AccountId = dto.AccountId;
        }
    }

    public static class SaleMapper
    {
        public static SaleResponseDto ToDto(this Sale s) => new(
            s.Id, s.SaleDate, s.FinalPrice, s.PaymentMethod,
            s.CarId, s.Car?.Title() ?? "", s.Car?.Vin ?? "",
            s.CustomerId, s.Customer?.FullName ?? "",
            s.EmployeeId, s.Employee?.FullName ?? "");
    }

    public static class TestDriveMapper
    {
        public static TestDriveResponseDto ToDto(this TestDrive t) => new(
            t.Id, t.ScheduledAt, t.Status, t.Comment,
            t.CarId, t.Car?.Title() ?? "",
            t.CustomerId, t.Customer?.FullName ?? "", t.Customer?.Phone ?? "",
            t.EmployeeId, t.Employee?.FullName ?? "");
    }
}
