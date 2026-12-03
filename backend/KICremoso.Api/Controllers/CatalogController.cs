using KICremoso.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KICremoso.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController(StoreDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<CatalogResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogResponse>> GetCatalog(CancellationToken cancellationToken)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .Where(category => category.Slug != "caixa-5l" && category.Slug != "caixa-10l")
            .OrderBy(category => category.SortOrder)
            .Select(category => new CatalogCategory(
                category.Id,
                category.Name,
                category.Slug,
                category.Products
                    .Where(product => product.IsPublished)
                    .OrderBy(product => product.Name)
                    .Select(product => new CatalogProduct(
                        product.Id,
                        product.Name,
                        product.Description,
                        product.Price,
                        product.WholesalePrice,
                        product.WholesaleMinimumQuantity,
                        product.ImageUrl,
                        product.IsAvailable))
                    .ToList(),
                category.Flavors
                    .OrderBy(flavor => flavor.Name)
                    .Select(flavor => new CatalogFlavor(flavor.Id, flavor.Name, flavor.IsAvailable, flavor.PriceOverride, flavor.IsFilled))
                    .ToList()))
            .ToListAsync(cancellationToken);

        return Ok(new CatalogResponse(categories));
    }
}

public sealed record CatalogResponse(IReadOnlyList<CatalogCategory> Categories);
public sealed record CatalogCategory(int Id, string Name, string Slug, IReadOnlyList<CatalogProduct> Products, IReadOnlyList<CatalogFlavor> Flavors);
public sealed record CatalogProduct(int Id, string Name, string? Description, decimal Price, decimal? WholesalePrice, int? WholesaleMinimumQuantity, string? ImageUrl, bool IsAvailable);
public sealed record CatalogFlavor(int Id, string Name, bool IsAvailable, decimal? PriceOverride, bool IsFilled);
