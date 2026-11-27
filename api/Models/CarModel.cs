using api.Enums;

namespace api.Models
{
    public class CarModel
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string Name { get; set; } = string.Empty;
        public BodyType BodyType { get; set; }

        public Brand? Brand { get; set; }
        public List<Car> Cars { get; set; } = new();
    }
}
