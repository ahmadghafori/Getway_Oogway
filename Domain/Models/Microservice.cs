using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Microservice
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public string? DestinationPath { get; set; }

    public int? DestinationPort { get; set; }

    public bool Ishttp { get; set; }

    public bool Ishttps { get; set; }

    public int LoadBalancingPolicy { get; set; }

    public virtual ICollection<MicroserviceProject> MicroserviceProjects { get; set; } = new List<MicroserviceProject>();

    public virtual ICollection<MicroserviceServer> MicroserviceServers { get; set; } = new List<MicroserviceServer>();
}
