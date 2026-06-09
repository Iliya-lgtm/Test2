using PracticeTest1.DTOs;

namespace PracticeTest1.Services;

public interface IPreservationService
{
    Task<ProjectDetailsDto?> GetProjectDetailsAsync(int projectId);
    Task<int> CreateArtifactWithProjectAsync(CreateArtifactRequestDto request);
}
