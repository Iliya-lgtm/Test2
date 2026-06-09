using Microsoft.AspNetCore.Mvc;
using PracticeTest1.Services;

namespace PracticeTest1.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IPreservationService _service;

    public ProjectsController(IPreservationService service)
    {
        _service = service;
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _service.GetProjectDetailsAsync(id);

        if (project is null)
        {
            return NotFound($"Project with ID {id} not found.");
        }

        return Ok(project);
    }
}
