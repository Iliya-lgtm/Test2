using System.ComponentModel.DataAnnotations;

namespace PracticeTest1.DTOs;


public class CreateArtifactRequestDto
{
    [Required]
    public ArtifactInputDto Artifact { get; set; } = null!;

    [Required]
    public ProjectInputDto Project { get; set; } = null!;
}

public class ArtifactInputDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [Required]
    public DateTime OriginDate { get; set; }

    [Range(1, int.MaxValue)]
    public int InstitutionId { get; set; }
}

public class ProjectInputDto
{
    [Required]
    [MaxLength(200)]
    public string Objective { get; set; } = null!;

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}
