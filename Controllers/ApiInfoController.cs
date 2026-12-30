using System.Reflection;
using Microsoft.AspNetCore.Mvc;

namespace UrlShortener.Controllers;

[ApiController]
[Route("api")]
public class ApiInfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var assemblyName = Assembly.GetExecutingAssembly().GetName();

        if (string.IsNullOrWhiteSpace(assemblyName.Name))
        {
            return Problem(
                title: "API metadata unavailable",
                detail: "Application assembly name is missing.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        if (assemblyName.Version is null)
        {
            return Problem(
                title: "API metadata unavailable",
                detail: "Application assembly version is missing.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return Ok(new
        {
            name = assemblyName.Name,
            version = assemblyName.Version.ToString(3),
        });
    }
}