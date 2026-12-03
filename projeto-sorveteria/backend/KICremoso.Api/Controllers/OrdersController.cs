using Microsoft.AspNetCore.Mvc;

namespace KICremoso.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    [HttpPost("validate-pickup-date")]
    [ProducesResponseType<PickupDateValidation>(StatusCodes.Status200OK)]
    public ActionResult<PickupDateValidation> ValidatePickupDate([FromBody] PickupDateRequest request)
    {
        var timeZoneId = OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo";
        var saoPaulo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, saoPaulo).DateTime);
        var daysInAdvance = request.PickupDate.DayNumber - today.DayNumber;
        var isValid = daysInAdvance >= 7;
        var message = isValid
            ? "A data atende à antecedência mínima de 7 dias completos."
            : "Escolha uma data com pelo menos 7 dias completos de antecedência, considerando o horário de São Paulo.";

        return Ok(new PickupDateValidation(isValid, today, daysInAdvance, message));
    }
}

public sealed record PickupDateRequest(DateOnly PickupDate);
public sealed record PickupDateValidation(bool IsValid, DateOnly ServerDateInSaoPaulo, int DaysInAdvance, string Message);
