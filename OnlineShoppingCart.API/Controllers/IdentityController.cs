namespace OnlineShopping.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class IdentityController : ControllerBase
{
    [HttpGet]
    public IActionResult GetIdentity()
    {
        // User.Claims is automatically populated by the JWT Bearer middleware
        var claims = User.Claims.Select(c => new { c.Type, c.Value });

        return Ok(claims);
    }
}