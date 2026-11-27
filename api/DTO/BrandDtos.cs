using System.ComponentModel.DataAnnotations;

namespace api.DTO
{
    public class BrandRequestDto
    {
        [Required, StringLength(50)] public string Name { get; set; } = string.Empty;
        [Required, StringLength(50)] public string Country { get; set; } = string.Empty;
    }

    public record BrandResponseDto(int Id, string Name, string Country, int ModelsCount);
}
