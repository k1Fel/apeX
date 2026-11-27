namespace api.Enums
{
    public enum BodyType { Sedan, Hatchback, SUV, Coupe, Wagon, Minivan, Pickup }
    public enum EngineType { Petrol, Diesel, Hybrid, Electric }
    public enum Transmission { Manual, Automatic }
    public enum CarStatus { Available, Reserved, Sold }
    public enum PaymentMethod { Cash, Card, Credit }
    public enum TestDriveStatus { Planned, Done, Cancelled }

    public static class Roles
    {
        public const string Admin = "admin";
        public const string Manager = "manager";
        public const string Customer = "customer";
        public const string Staff = Admin + "," + Manager;
        public static readonly string[] All = { Admin, Manager, Customer };
    }
}
