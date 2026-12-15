using System.ComponentModel.DataAnnotations;

namespace CoreApp.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IconName { get; set; } = "box";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public class SaveCategoryRequestDto
{
    [Required(ErrorMessage = "نام دسته‌بندی الزامی است.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "شناسه انگلیسی (Slug) الزامی است.")]
    [StringLength(120, MinimumLength = 2)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string IconName { get; set; } = "box";

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
