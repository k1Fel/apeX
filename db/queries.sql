/* =====================================================================
   apeX — інформаційно-пошукові запити (розділ 4.3.3 КР)
   СУБД: Microsoft SQL Server. Аналоги в API: Services/ReportService.cs
   ===================================================================== */
USE apex;
GO

/* ---------- Представлення: повна інформація про авто ---------- */
CREATE OR ALTER VIEW v_CarDetails AS
SELECT c.Id, b.Name AS Brand, m.Name AS Model, m.BodyType, c.Vin, c.[Year], c.Color,
       c.EngineType, c.EngineVolume, c.Transmission, c.Mileage, c.Price, c.[Status], c.ArrivalDate
FROM Cars c
JOIN CarModels m ON m.Id = c.CarModelId
JOIN Brands    b ON b.Id = m.BrandId;
GO

/* ---------- Представлення: продажі з усіма учасниками ---------- */
CREATE OR ALTER VIEW v_SaleDetails AS
SELECT s.Id, s.SaleDate, s.FinalPrice, s.PaymentMethod,
       cd.Brand, cd.Model, cd.[Year], cd.Vin,
       cu.FullName AS Customer, cu.Phone AS CustomerPhone,
       e.FullName  AS Manager
FROM Sales s
JOIN v_CarDetails cd ON cd.Id = s.CarId
JOIN Customers   cu ON cu.Id = s.CustomerId
JOIN Employees   e  ON e.Id  = s.EmployeeId;
GO

/* 1. Пошук авто в наявності за параметрами (марка, ціна, тип двигуна) */
DECLARE @Brand NVARCHAR(50) = N'Toyota', @PriceFrom DECIMAL(12,2) = 20000, @PriceTo DECIMAL(12,2) = 50000;
SELECT *
FROM v_CarDetails
WHERE [Status] = 'Available'
  AND (@Brand IS NULL OR Brand = @Brand)
  AND Price BETWEEN @PriceFrom AND @PriceTo
ORDER BY Price;

/* 2. Наявність авто по марках */
SELECT Brand, COUNT(*) AS AvailableCount, MIN(Price) AS MinPrice,
       CAST(AVG(Price) AS DECIMAL(12,2)) AS AvgPrice, MAX(Price) AS MaxPrice
FROM v_CarDetails
WHERE [Status] = 'Available'
GROUP BY Brand
ORDER BY AvailableCount DESC;

/* 3. Продажі за період з підсумком */
DECLARE @From DATE = DATEADD(MONTH, -3, GETDATE()), @To DATE = GETDATE();
SELECT * FROM v_SaleDetails
WHERE SaleDate >= @From AND SaleDate < DATEADD(DAY, 1, @To)
ORDER BY SaleDate;

SELECT COUNT(*) AS SalesCount, SUM(FinalPrice) AS Revenue, CAST(AVG(FinalPrice) AS DECIMAL(12,2)) AS AvgCheck
FROM Sales
WHERE SaleDate >= @From AND SaleDate < DATEADD(DAY, 1, @To);

/* 4. Рейтинг менеджерів за виручкою */
SELECT e.Id, e.FullName, e.Position,
       COUNT(s.Id)                  AS SalesCount,
       ISNULL(SUM(s.FinalPrice), 0) AS Revenue,
       (SELECT COUNT(*) FROM TestDrives t WHERE t.EmployeeId = e.Id AND t.[Status] = 'Done') AS TestDrivesDone
FROM Employees e
LEFT JOIN Sales s ON s.EmployeeId = e.Id
GROUP BY e.Id, e.FullName, e.Position
ORDER BY Revenue DESC;

/* 5. Топ-5 найпопулярніших марок */
SELECT TOP (5) Brand, COUNT(*) AS SalesCount, SUM(FinalPrice) AS Revenue
FROM v_SaleDetails
GROUP BY Brand
ORDER BY SalesCount DESC, Revenue DESC;

/* 6. Виручка по місяцях поточного року */
SELECT MONTH(SaleDate) AS [Month], COUNT(*) AS SalesCount, SUM(FinalPrice) AS Revenue
FROM Sales
WHERE YEAR(SaleDate) = YEAR(GETDATE())
GROUP BY MONTH(SaleDate)
ORDER BY [Month];

/* 7. Авто, що стоять на складі довше 60 днів */
SELECT Id, Brand, Model, [Year], Vin, Price, ArrivalDate,
       DATEDIFF(DAY, ArrivalDate, GETDATE()) AS DaysInStock
FROM v_CarDetails
WHERE [Status] <> 'Sold' AND ArrivalDate <= DATEADD(DAY, -60, GETDATE())
ORDER BY DaysInStock DESC;

/* 8. Тест-драйви на обрану дату */
DECLARE @Day DATE = DATEADD(DAY, 1, CAST(GETDATE() AS DATE));
SELECT t.ScheduledAt, t.[Status], cd.Brand, cd.Model, cu.FullName AS Customer, cu.Phone, e.FullName AS Manager
FROM TestDrives t
JOIN v_CarDetails cd ON cd.Id = t.CarId
JOIN Customers   cu ON cu.Id = t.CustomerId
JOIN Employees   e  ON e.Id  = t.EmployeeId
WHERE CAST(t.ScheduledAt AS DATE) = @Day
ORDER BY t.ScheduledAt;

/* 9. Історія клієнта: покупки та сума витрат */
DECLARE @CustomerId INT = 2;
SELECT cu.FullName, COUNT(s.Id) AS Purchases, ISNULL(SUM(s.FinalPrice), 0) AS TotalSpent
FROM Customers cu
LEFT JOIN Sales s ON s.CustomerId = cu.Id
WHERE cu.Id = @CustomerId
GROUP BY cu.FullName;
