namespace KICremoso.Api.Models;

public sealed class Flavor
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal? PriceOverride { get; set; }
    public bool IsFilled { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;
}
