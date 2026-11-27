using api.Enums;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    // Тестові дані. Виконується при старті, якщо таблиця Brands порожня
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db)
        {
            if (await db.Brands.AnyAsync()) return;

            var now = DateTime.Now;
            string Hash(string p) => BCrypt.Net.BCrypt.HashPassword(p);

            // ---- Акаунти ----
            var admin = new Account { UserName = "admin", Email = "admin@apex.ua", PasswordHash = Hash("Admin123!"), Role = Roles.Admin };
            var mgr1 = new Account { UserName = "o.kovalenko", Email = "manager@apex.ua", PasswordHash = Hash("Manager123!"), Role = Roles.Manager };
            var cust1 = new Account { UserName = "ivan.petrenko", Email = "customer@apex.ua", PasswordHash = Hash("Customer123!"), Role = Roles.Customer };
            db.Accounts.AddRange(admin, mgr1, cust1);

            // ---- Марки та моделі ----
            Brand B(string n, string c) => new() { Name = n, Country = c };
            var toyota = B("Toyota", "Японія"); var bmw = B("BMW", "Німеччина"); var vw = B("Volkswagen", "Німеччина");
            var skoda = B("Skoda", "Чехія"); var hyundai = B("Hyundai", "Південна Корея"); var tesla = B("Tesla", "США");
            db.Brands.AddRange(toyota, bmw, vw, skoda, hyundai, tesla);

            CarModel M(Brand b, string n, BodyType t) => new() { Brand = b, Name = n, BodyType = t };
            var camry = M(toyota, "Camry", BodyType.Sedan); var rav4 = M(toyota, "RAV4", BodyType.SUV);
            var x5 = M(bmw, "X5", BodyType.SUV); var s3 = M(bmw, "3 Series", BodyType.Sedan);
            var golf = M(vw, "Golf", BodyType.Hatchback); var passat = M(vw, "Passat", BodyType.Wagon);
            var octavia = M(skoda, "Octavia", BodyType.Sedan); var kodiaq = M(skoda, "Kodiaq", BodyType.SUV);
            var tucson = M(hyundai, "Tucson", BodyType.SUV); var ioniq5 = M(hyundai, "Ioniq 5", BodyType.Hatchback);
            var model3 = M(tesla, "Model 3", BodyType.Sedan); var modelY = M(tesla, "Model Y", BodyType.SUV);
            db.CarModels.AddRange(camry, rav4, x5, s3, golf, passat, octavia, kodiaq, tucson, ioniq5, model3, modelY);

            // ---- Авто ----
            var n = 0;
            Car C(CarModel m, string wmi, int year, string color, EngineType et, decimal? vol, Transmission tr,
                  int km, decimal price, int daysAgo) => new()
            {
                CarModel = m, Vin = $"{wmi}ZZZZ{++n:D10}", Year = year, Color = color, EngineType = et,
                EngineVolume = vol, Transmission = tr, Mileage = km, Price = price, ArrivalDate = now.AddDays(-daysAgo)
            };
            var cars = new[]
            {
                C(camry,   "JTN", 2024, "Білий",    EngineType.Hybrid,   2.5m, Transmission.Automatic, 0,     42000, 15),
                C(camry,   "JTN", 2022, "Чорний",   EngineType.Petrol,   2.5m, Transmission.Automatic, 38000, 29500, 95),
                C(rav4,    "JTM", 2024, "Сірий",    EngineType.Hybrid,   2.5m, Transmission.Automatic, 0,     45500, 20),
                C(x5,      "WBA", 2023, "Синій",    EngineType.Diesel,   3.0m, Transmission.Automatic, 12000, 78000, 40),
                C(s3,      "WBA", 2021, "Білий",    EngineType.Petrol,   2.0m, Transmission.Automatic, 54000, 33000, 130),
                C(golf,    "WVW", 2023, "Червоний", EngineType.Petrol,   1.4m, Transmission.Manual,    9000,  24500, 30),
                C(passat,  "WVW", 2020, "Сірий",    EngineType.Diesel,   2.0m, Transmission.Automatic, 98000, 19900, 200),
                C(octavia, "TMB", 2024, "Зелений",  EngineType.Petrol,   1.5m, Transmission.Automatic, 0,     27800, 10),
                C(octavia, "TMB", 2022, "Сріблястий", EngineType.Diesel, 2.0m, Transmission.Manual,    61000, 18500, 75),
                C(kodiaq,  "TMB", 2023, "Чорний",   EngineType.Diesel,   2.0m, Transmission.Automatic, 21000, 38900, 50),
                C(tucson,  "KMH", 2024, "Білий",    EngineType.Hybrid,   1.6m, Transmission.Automatic, 0,     36500, 25),
                C(ioniq5,  "KMH", 2023, "Сірий",    EngineType.Electric, null, Transmission.Automatic, 15000, 41000, 65),
                C(model3,  "5YJ", 2023, "Червоний", EngineType.Electric, null, Transmission.Automatic, 18000, 37500, 45),
                C(modelY,  "7SA", 2024, "Білий",    EngineType.Electric, null, Transmission.Automatic, 0,     49900, 5),
                C(rav4,    "JTM", 2021, "Синій",    EngineType.Petrol,   2.0m, Transmission.Automatic, 72000, 26000, 160),
                C(golf,    "WVW", 2019, "Чорний",   EngineType.Petrol,   1.4m, Transmission.Manual,    110000, 13500, 220),
            };
            db.Cars.AddRange(cars);

            // ---- Працівники ----
            var e1 = new Employee { FullName = "Коваленко Олег Петрович", Position = "Менеджер з продажу", Phone = "+380501112233", HireDate = now.AddYears(-3).Date, Account = mgr1 };
            var e2 = new Employee { FullName = "Шевченко Анна Василівна", Position = "Менеджер з продажу", Phone = "+380672223344", HireDate = now.AddYears(-1).Date };
            var e3 = new Employee { FullName = "Бондар Максим Ігорович", Position = "Старший менеджер", Phone = "+380933334455", HireDate = now.AddYears(-5).Date };
            db.Employees.AddRange(e1, e2, e3);

            // ---- Клієнти ----
            var c1 = new Customer { FullName = "Петренко Іван Миколайович", Phone = "+380501234567", Email = "customer@apex.ua", Account = cust1 };
            var c2 = new Customer { FullName = "Мельник Олена Сергіївна", Phone = "+380671234567", Email = "melnyk@gmail.com" };
            var c3 = new Customer { FullName = "Ткаченко Андрій Олексійович", Phone = "+380931234567" };
            var c4 = new Customer { FullName = "Кравченко Марія Андріївна", Phone = "+380661234567", Email = "kravchenko@ukr.net" };
            var c5 = new Customer { FullName = "Олійник Дмитро Васильович", Phone = "+380981234567" };
            db.Customers.AddRange(c1, c2, c3, c4, c5);

            // ---- Продажі (авто отримують статус Sold) ----
            Sale S(Car car, Customer c, Employee e, decimal discount, PaymentMethod pm, int daysAgo)
            {
                car.Status = CarStatus.Sold;
                return new Sale { Car = car, Customer = c, Employee = e, FinalPrice = car.Price - discount, PaymentMethod = pm, SaleDate = now.AddDays(-daysAgo) };
            }
            db.Sales.AddRange(
                S(cars[1], c2, e1, 500, PaymentMethod.Card, 60),
                S(cars[4], c3, e3, 1000, PaymentMethod.Credit, 100),
                S(cars[8], c1, e1, 0, PaymentMethod.Cash, 40),
                S(cars[6], c4, e2, 900, PaymentMethod.Cash, 150),
                S(cars[12], c5, e3, 0, PaymentMethod.Credit, 20),
                S(cars[3], c2, e1, 2000, PaymentMethod.Credit, 8));

            // ---- Тест-драйви ----
            TestDrive T(Car car, Customer c, Employee e, int dayOffset, int hour, TestDriveStatus st) => new()
            {
                Car = car, Customer = c, Employee = e, Status = st,
                ScheduledAt = now.Date.AddDays(dayOffset).AddHours(hour)
            };
            cars[13].Status = CarStatus.Reserved;
            db.TestDrives.AddRange(
                T(cars[0], c1, e1, -10, 11, TestDriveStatus.Done),
                T(cars[3], c2, e1, -12, 14, TestDriveStatus.Done),
                T(cars[9], c3, e2, -3, 12, TestDriveStatus.Cancelled),
                T(cars[13], c4, e3, 1, 10, TestDriveStatus.Planned),
                T(cars[2], c5, e2, 2, 15, TestDriveStatus.Planned),
                T(cars[11], c1, e1, 3, 13, TestDriveStatus.Planned));

            db.Favorites.Add(new Favorite { Account = cust1, Car = cars[13] });

            await db.SaveChangesAsync();
        }
    }
}
