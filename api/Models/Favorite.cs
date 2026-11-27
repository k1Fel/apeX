namespace api.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int CarId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Account? Account { get; set; }
        public Car? Car { get; set; }
    }
}
