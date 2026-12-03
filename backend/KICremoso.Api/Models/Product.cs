namespace KICremoso.Api.Models;

public sealed class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? WholesalePrice { get; set; }
    public int? WholesaleMinimumQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsPublished { get; set; }
    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;
}
