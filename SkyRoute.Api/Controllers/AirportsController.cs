using Microsoft.AspNetCore.Mvc;
using SkyRoute.Infrastructure.SeedData;

namespace SkyRoute.Api.Controllers;

[ApiController]
[Route("api/airports")]
public class AirportsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(AirportSeed.Airports.Select(a => new
    {
        a.Code,
        a.Name,
        a.City,
        a.Country
    }));
}
