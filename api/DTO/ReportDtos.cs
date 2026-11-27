namespace api.DTO
{
    public record StockByBrandDto(string Brand, int AvailableCount, decimal MinPrice, decimal AvgPrice, decimal MaxPrice);

    public record SalesSummaryDto(DateTime From, DateTime To, int SalesCount, decimal Revenue, decimal AvgCheck, IReadOnlyList<SaleResponseDto> Sales);

    public record ManagerRatingDto(int EmployeeId, string FullName, string Position, int SalesCount, decimal Revenue, int TestDrivesDone);

    public record PopularBrandDto(string Brand, int SalesCount, decimal Revenue);

    public record MonthlyRevenueDto(int Year, int Month, int SalesCount, decimal Revenue);

    public record StaleCarDto(int CarId, string CarTitle, string Vin, decimal Price, DateTime ArrivalDate, int DaysInStock);

    public record CustomerHistoryDto(CustomerResponseDto Customer, decimal TotalSpent,
        IReadOnlyList<SaleResponseDto> Purchases, IReadOnlyList<TestDriveResponseDto> TestDrives);
}
