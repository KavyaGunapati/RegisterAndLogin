
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ValuesController : ControllerBase
{
    [HttpGet("admin-data")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminData()
    {
        return Ok(new string[] { "AdminSecret1", "AdminSecret2" });
    }

    // ✅ This endpoint requires authentication
    [HttpGet("secure-data")]
    [Authorize] // Only accessible with a valid JWT token
    public IActionResult GetSecureData()
    {
        return Ok(new string[] { "SecretValue1", "SecretValue2", "SecretValue3" });
    }

    // ✅ This endpoint is public
    [HttpGet("public-data")]
    [AllowAnonymous]
    public IActionResult GetPublicData()
    {
        return Ok(new string[] { "PublicValue1", "PublicValue2" });
    }
}
