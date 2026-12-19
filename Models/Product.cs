using System.ComponentModel.DataAnnotations;

namespace InventoryHub.Models;

/// <summary>A product in the inventory.</summary>
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be 2-80 characters.")]
    public string Name { get; set; } = "";

    [Range(0, 1_000_000, ErrorMessage = "Price must be between 0 and 1,000,000.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Stock must be between 0 and 100,000.")]
    public int Stock { get; set; }

    public string Category { get; set; } = "General";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Create/update payload (no Id, no timestamp).</summary>
public class ProductInput
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be 2-80 characters.")]
    public string Name { get; set; } = "";

    [Range(0, 1_000_000, ErrorMessage = "Price must be between 0 and 1,000,000.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Stock must be between 0 and 100,000.")]
    public int Stock { get; set; }

    public string Category { get; set; } = "General";

    public List<string> Validate()
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(this, new ValidationContext(this), results, validateAllProperties: true);
        return results.Select(x => x.ErrorMessage ?? "Invalid value.").ToList();
    }
}

/// <summary>Uniform envelope for every API response.</summary>
public record ApiResponse<T>(bool Success, T? Data, string? Error, int? Page = null, int? PageSize = null, int? Total = null)
{
    public static ApiResponse<T> Ok(T data, int? page = null, int? pageSize = null, int? total = null) =>
        new(true, data, null, page, pageSize, total);

    public static ApiResponse<T> Fail(string error) => new(false, default, error);
}
