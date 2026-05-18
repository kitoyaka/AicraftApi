using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AircraftApi.Data;   // Перевір, чи такий namespace
using AircraftApi.Models; // Для виправлення помилки "AircraftSpec could not be found"
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace AicraftApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetectionController : ControllerBase
    {
        private readonly YoloInterfaceService _yoloService;
        private readonly AppDbContext _context;

        public DetectionController(YoloInterfaceService yoloService, AppDbContext context)
        {
            _yoloService = yoloService;
            _context = context;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не завантажено");

            try
            {
                
                using var stream = file.OpenReadStream();

                
                string label = _yoloService.Predict(stream); 

                if (string.IsNullOrEmpty(label))
                    return Ok(new { message = "Об'єкт не розпізнано" });

                
                var specs = await _context.AircraftSpecs
                    .FirstOrDefaultAsync(x => x.ClassName == label);

                
                return Ok(new
                {
                    DetectedClass = label,
                    Details = specs ?? new AircraftSpec 
                    { 
                        DisplayName = label, 
                        Description = "Опис відсутній у базі даних" 
                    }
                });
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, $"Помилка обробки: {ex.Message}");
            }
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAircraft()
        {
            try
            {
                
                var allSpecs = await _context.AircraftSpecs.ToListAsync();
                return Ok(allSpecs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка бази даних: {ex.Message}");
            }
        }
    }
}