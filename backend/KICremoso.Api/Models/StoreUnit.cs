namespace KICremoso.Api.Models;

public sealed class StoreUnit
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public string? Phone { get; set; }
    public string? BusinessHours { get; set; }
    public string? IfoodUrl { get; set; }
    public int SortOrder { get; set; }
}
