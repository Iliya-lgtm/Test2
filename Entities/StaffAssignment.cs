using System;
using System.Collections.Generic;

namespace PracticeTest1.Entities;

public partial class StaffAssignment
{
    public int StaffId { get; set; }

    public int ProjectId { get; set; }

    public string Role { get; set; } = null!;

    public virtual PreservationProject Project { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;
}
