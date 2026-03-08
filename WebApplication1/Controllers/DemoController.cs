using Microsoft.AspNetCore.Mvc;
using MiddlewareFiltersApi.Filters;

namespace MiddlewareFiltersApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DemoController : ControllerBase
{
    [HttpGet("short")]
    [ResponseSizeFilter]
    public IActionResult GetShortResponse()
    {
        return Ok("Це короткий респонс.");
    }

    [HttpGet("long")]
    [ResponseSizeFilter]
    public IActionResult GetLongResponse()
    {
        return Ok("Це дуже довгий респонс, який спеціально створений для того, щоб перевищити обмеження у 200 символів. Якщо фільтр працює правильно, то при виклику цього ендпоінта повинна виникнути помилка, тому що довжина відповіді буде занадто великою.");
    }

    [HttpGet("user")]
    [ResponseSizeFilter]
    public IActionResult GetUser()
    {
        return Ok(new
        {
            Id = 1,
            Name = "Ivan",
            Surname = "Petrenko",
            Email = "ivan@gmail.com"
        });
    }
}