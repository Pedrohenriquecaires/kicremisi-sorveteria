namespace KICremoso.Api.Models;

public sealed class ProductCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public int SortOrder { get; set; }
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Flavor> Flavors { get; set; } = [];
}
