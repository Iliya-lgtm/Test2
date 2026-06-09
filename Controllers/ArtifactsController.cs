using Microsoft.AspNetCore.Mvc;
using PracticeTest1.DTOs;
using PracticeTest1.Exceptions;
using PracticeTest1.Services;

namespace PracticeTest1.Controllers;

[ApiController]
[Route("api/artifacts")]
public class ArtifactsController : ControllerBase
{
    private readonly IPreservationService _service;

    public ArtifactsController(IPreservationService service)
    {
        _service = service;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateArtifact([FromBody] CreateArtifactRequestDto request)
    {
        try
        {
            var projectId = await _service.CreateArtifactWithProjectAsync(request);

            return Created(
                $"/api/projects/{projectId}",
                new ProjectCreatedDto { ProjectId = projectId });
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
