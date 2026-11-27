using System.ComponentModel.DataAnnotations;
using api.Enums;

namespace api.DTO
{
    public class CarModelRequestDto
    {
        [Required] public int BrandId { get; set; }
        [Required, StringLength(50)] public string Name { get; set; } = string.Empty;
        [Required, EnumDataType(typeof(BodyType))] public BodyType BodyType { get; set; }
    }

    public record CarModelResponseDto(int Id, int BrandId, string BrandName, string Name, BodyType BodyType);
}
