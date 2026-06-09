using System;
using System.Collections.Generic;

namespace PracticeTest1.Entities;

public partial class Institution
{
    public int InstitutionId { get; set; }

    public string Name { get; set; } = null!;

    public int FoundedYear { get; set; }

    public virtual ICollection<Artifact> Artifacts { get; set; } = new List<Artifact>();
}
