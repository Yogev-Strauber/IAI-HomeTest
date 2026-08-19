using System.ComponentModel.DataAnnotations;

namespace AdsService.DTOs;

public class CreateAdRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 2)]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Url]
    [StringLength(500)]
    public string? ImageUrl { get; set; }
}