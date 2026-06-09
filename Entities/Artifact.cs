using System;
using System.Collections.Generic;

namespace PracticeTest1.Entities;

public partial class Artifact
{
    public int ArtifactId { get; set; }

    public string Name { get; set; } = null!;

    public DateTime OriginDate { get; set; }

    public int InstitutionId { get; set; }

    public virtual Institution Institution { get; set; } = null!;

    public virtual ICollection<PreservationProject> PreservationProjects { get; set; } = new List<PreservationProject>();
}
