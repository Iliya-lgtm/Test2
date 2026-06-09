namespace PracticeTest1.DTOs;

public class ProjectDetailsDto
{
    public int ProjectId { get; set; }

    public string Objective { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public ProjectArtifactDto Artifact { get; set; } = null!;

    public List<ProjectStaffAssignmentDto> StaffAssignments { get; set; } = new();
}

public class ProjectArtifactDto
{
    public string Name { get; set; } = null!;

    public DateTime OriginDate { get; set; }

    public ArtifactInstitutionDto Institution { get; set; } = null!;
}

public class ArtifactInstitutionDto
{
    public int InstitutionId { get; set; }

    public string Name { get; set; } = null!;

    public int FoundedYear { get; set; }
}

public class ProjectStaffAssignmentDto
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateTime HireDate { get; set; }

    public string Role { get; set; } = null!;
}
