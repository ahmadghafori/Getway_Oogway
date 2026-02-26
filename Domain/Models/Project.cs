using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Project
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MicroserviceProject> MicroserviceProjects { get; set; } = new List<MicroserviceProject>();
}
