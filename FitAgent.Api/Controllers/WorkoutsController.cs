using Microsoft.AspNetCore.Mvc;

namespace FitAgent.Api.Controllers;

[ApiController]

[Route("api/[controller]")]
public class WorkoutsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetWorkouts()
    {
        return Ok(new[] { "Workouts 1", "Workouts 2" });
    }
}