using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using AircraftApi.Data;
using AircraftApi.Models;

[Route("api/[controller]")]
[ApiController]
public class AirCraftController : ControllerBase
{

    private readonly YoloInterfaceService _yoloService;
    private readonly AppDbContext _dbContext;
    public AirCraftController(YoloInterfaceService yoloService, AppDbContext dbContext)
    {
        _yoloService = yoloService;
        _dbContext = dbContext;
    }
    
    [HttpPost("analyze")]
    public IActionResult Analyze(IFormFile image)
    {
        if(image == null) return BadRequest(new { message = "No file uploaded" });

        using var stream = image.OpenReadStream();

        string detectedClass= _yoloService.Predict(stream);
        var info = GetAircraftSpecs(detectedClass);


        return Ok(new
        {
            name = detectedClass,
            confidence = 0.95, // Заглушка покишо
            specs = info
        });
    }


    private object GetAircraftSpecs(string className)
    {
        // Заглушка данных для примера
        return new
        {
            maxSpeed = "1000 km/h",
            range = "2000 km",
            crew = 2
        };
    }

}