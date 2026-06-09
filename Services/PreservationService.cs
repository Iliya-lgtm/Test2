using Microsoft.EntityFrameworkCore;
using PracticeTest1.DTOs;
using PracticeTest1.Entities;
using PracticeTest1.Exceptions;

namespace PracticeTest1.Services;

public class PreservationService : IPreservationService
{
    private readonly AppDbContext _context;

    public PreservationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectDetailsDto?> GetProjectDetailsAsync(int projectId)
    {
        return await _context.PreservationProjects
            .Where(p => p.ProjectId == projectId)
            .Select(p => new ProjectDetailsDto
            {
                ProjectId = p.ProjectId,
                Objective = p.Objective,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Artifact = new ProjectArtifactDto
                {
                    Name = p.Artifact.Name,
                    OriginDate = p.Artifact.OriginDate,
                    Institution = new ArtifactInstitutionDto
                    {
                        InstitutionId = p.Artifact.Institution.InstitutionId,
                        Name = p.Artifact.Institution.Name,
                        FoundedYear = p.Artifact.Institution.FoundedYear
                    }
                },
                StaffAssignments = p.StaffAssignments
                    .Select(sa => new ProjectStaffAssignmentDto
                    {
                        FirstName = sa.Staff.FirstName,
                        LastName = sa.Staff.LastName,
                        HireDate = sa.Staff.HireDate,
                        Role = sa.Role
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> CreateArtifactWithProjectAsync(CreateArtifactRequestDto request)
    {
        var institutionExists = await _context.Institutions
            .AnyAsync(i => i.InstitutionId == request.Artifact.InstitutionId);

        if (!institutionExists)
        {
            throw new NotFoundException(
                $"Institution with ID {request.Artifact.InstitutionId} not found.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var artifact = new Artifact
            {
                Name = request.Artifact.Name,
                OriginDate = request.Artifact.OriginDate,
                InstitutionId = request.Artifact.InstitutionId
            };
            _context.Artifacts.Add(artifact);
            await _context.SaveChangesAsync(); 

            var project = new PreservationProject
            {
                ArtifactId = artifact.ArtifactId,
                Objective = request.Project.Objective,
                StartDate = request.Project.StartDate,
                EndDate = request.Project.EndDate
            };
            _context.PreservationProjects.Add(project);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return project.ProjectId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
