using System.Reflection;
using Microsoft.AspNetCore.Mvc;


[Route("api/[controller]")]
[ApiController]
public class AirCraftController : ControllerBase
{
    
    [HttpPost("analyze")]
    public IActionResult Analyze(IFormFile image)
    {
        if(image == null) return BadRequest(new { message = "No file uploaded" });
        return Ok(new { message = "File analyzed successfully" });
    }

}