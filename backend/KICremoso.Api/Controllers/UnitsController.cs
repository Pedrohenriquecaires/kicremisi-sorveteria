using KICremoso.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KICremoso.Api.Controllers;

[ApiController]
[Route("api/units")]
public sealed class UnitsController(StoreDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UnitResponse>>> GetUnits(CancellationToken cancellationToken)
    {
        var units = await db.StoreUnits.AsNoTracking()
            .OrderBy(unit => unit.SortOrder)
            .Select(unit => new UnitResponse(unit.Id, unit.Name, unit.Address, unit.Phone, unit.BusinessHours, unit.IfoodUrl))
            .ToListAsync(cancellationToken);
        return Ok(units);
    }
}

public sealed record UnitResponse(int Id, string Name, string Address, string? Phone, string? BusinessHours, string? IfoodUrl);
