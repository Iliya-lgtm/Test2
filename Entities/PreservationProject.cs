using System;
using System.Collections.Generic;

namespace PracticeTest1.Entities;

public partial class PreservationProject
{
    public int ProjectId { get; set; }

    public int ArtifactId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Objective { get; set; } = null!;

    public virtual Artifact Artifact { get; set; } = null!;

    public virtual ICollection<StaffAssignment> StaffAssignments { get; set; } = new List<StaffAssignment>();
}
