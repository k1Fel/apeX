using api.Enums;
using api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<CarModel> CarModels => Set<CarModel>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<TestDrive> TestDrives => Set<TestDrive>();
        public DbSet<Favorite> Favorites => Set<Favorite>();

        // CHECK ([Col] IN ('A','B',...)) для enum, що зберігаються рядком
        private static string InCheck<TEnum>(string column) where TEnum : struct, Enum =>
            $"[{column}] IN ({string.Join(",", Enum.GetNames<TEnum>().Select(n => $"'{n}'"))})";

        private static PropertyBuilder<TEnum> EnumAsString<TEnum>(PropertyBuilder<TEnum> p) =>
            p.HasConversion<string>().HasMaxLength(20).IsRequired();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Account>(e =>
            {
                e.ToTable("Accounts", t => t.HasCheckConstraint("CK_Accounts_Role",
                    $"[Role] IN ({string.Join(",", Roles.All.Select(r => $"'{r}'"))})"));
                e.Property(a => a.UserName).HasMaxLength(50).IsRequired();
                e.Property(a => a.Email).HasMaxLength(100).IsRequired();
                e.Property(a => a.PasswordHash).HasMaxLength(100).IsRequired();
                e.Property(a => a.Role).HasMaxLength(20).IsRequired();
                e.HasIndex(a => a.Email).IsUnique();
                e.HasIndex(a => a.UserName).IsUnique();
            });

            mb.Entity<RefreshToken>(e =>
            {
                e.Property(r => r.Token).HasMaxLength(200).IsRequired();
                e.HasIndex(r => r.Token).IsUnique();
                e.HasOne(r => r.Account).WithMany().HasForeignKey(r => r.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<Brand>(e =>
            {
                e.Property(b => b.Name).HasMaxLength(50).IsRequired();
                e.Property(b => b.Country).HasMaxLength(50).IsRequired();
                e.HasIndex(b => b.Name).IsUnique();
            });

            mb.Entity<CarModel>(e =>
            {
                e.ToTable("CarModels", t => t.HasCheckConstraint("CK_CarModels_BodyType", InCheck<BodyType>("BodyType")));
                e.Property(m => m.Name).HasMaxLength(50).IsRequired();
                EnumAsString(e.Property(m => m.BodyType));
                e.HasIndex(m => new { m.BrandId, m.Name }).IsUnique();
                e.HasOne(m => m.Brand).WithMany(b => b.Models).HasForeignKey(m => m.BrandId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Car>(e =>
            {
                e.ToTable("Cars", t =>
                {
                    t.HasCheckConstraint("CK_Cars_Vin", "LEN([Vin]) = 17");
                    t.HasCheckConstraint("CK_Cars_Year", "[Year] BETWEEN 1990 AND 2100");
                    t.HasCheckConstraint("CK_Cars_Price", "[Price] > 0");
                    t.HasCheckConstraint("CK_Cars_Mileage", "[Mileage] >= 0");
                    t.HasCheckConstraint("CK_Cars_EngineVolume", "[EngineVolume] IS NULL OR ([EngineVolume] > 0 AND [EngineVolume] <= 10)");
                    t.HasCheckConstraint("CK_Cars_EngineType", InCheck<EngineType>("EngineType"));
                    t.HasCheckConstraint("CK_Cars_Transmission", InCheck<Transmission>("Transmission"));
                    t.HasCheckConstraint("CK_Cars_Status", InCheck<CarStatus>("Status"));
                });
                e.Property(c => c.Vin).HasMaxLength(17).IsFixedLength().IsRequired();
                e.Property(c => c.Color).HasMaxLength(30).IsRequired();
                e.Property(c => c.EngineVolume).HasPrecision(3, 1);
                e.Property(c => c.Price).HasPrecision(12, 2);
                e.Property(c => c.ImageUrl).HasMaxLength(500);
                EnumAsString(e.Property(c => c.EngineType));
                EnumAsString(e.Property(c => c.Transmission));
                EnumAsString(e.Property(c => c.Status));
                e.HasIndex(c => c.Vin).IsUnique();
                e.HasIndex(c => c.Status);
                e.HasOne(c => c.CarModel).WithMany(m => m.Cars).HasForeignKey(c => c.CarModelId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Customer>(e =>
            {
                e.Property(c => c.FullName).HasMaxLength(100).IsRequired();
                e.Property(c => c.Phone).HasMaxLength(20).IsRequired();
                e.Property(c => c.Email).HasMaxLength(100);
                e.HasIndex(c => c.Phone).IsUnique();
                e.HasIndex(c => c.AccountId).IsUnique().HasFilter("[AccountId] IS NOT NULL");
                e.HasOne(c => c.Account).WithMany().HasForeignKey(c => c.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            mb.Entity<Employee>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Position).HasMaxLength(50).IsRequired();
                e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
                e.Property(x => x.HireDate).HasColumnType("date");
                e.HasIndex(x => x.Phone).IsUnique();
                e.HasIndex(x => x.AccountId).IsUnique().HasFilter("[AccountId] IS NOT NULL");
                e.HasOne(x => x.Account).WithMany().HasForeignKey(x => x.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            mb.Entity<Sale>(e =>
            {
                e.ToTable("Sales", t =>
                {
                    t.HasCheckConstraint("CK_Sales_FinalPrice", "[FinalPrice] > 0");
                    t.HasCheckConstraint("CK_Sales_PaymentMethod", InCheck<PaymentMethod>("PaymentMethod"));
                });
                e.Property(s => s.FinalPrice).HasPrecision(12, 2);
                EnumAsString(e.Property(s => s.PaymentMethod));
                e.HasIndex(s => s.CarId).IsUnique(); // одне авто — один продаж
                e.HasIndex(s => s.SaleDate);
                e.HasOne(s => s.Car).WithOne(c => c.Sale).HasForeignKey<Sale>(s => s.CarId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(s => s.Customer).WithMany(c => c.Sales).HasForeignKey(s => s.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(s => s.Employee).WithMany(x => x.Sales).HasForeignKey(s => s.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<TestDrive>(e =>
            {
                e.ToTable("TestDrives", t => t.HasCheckConstraint("CK_TestDrives_Status", InCheck<TestDriveStatus>("Status")));
                e.Property(t => t.Comment).HasMaxLength(500);
                EnumAsString(e.Property(t => t.Status));
                e.HasIndex(t => new { t.CarId, t.ScheduledAt }).IsUnique();
                e.HasOne(t => t.Car).WithMany(c => c.TestDrives).HasForeignKey(t => t.CarId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(t => t.Customer).WithMany(c => c.TestDrives).HasForeignKey(t => t.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(t => t.Employee).WithMany(x => x.TestDrives).HasForeignKey(t => t.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Favorite>(e =>
            {
                e.HasIndex(f => new { f.AccountId, f.CarId }).IsUnique();
                e.HasOne(f => f.Account).WithMany().HasForeignKey(f => f.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(f => f.Car).WithMany().HasForeignKey(f => f.CarId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
