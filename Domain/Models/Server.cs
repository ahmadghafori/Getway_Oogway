using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Server
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public virtual ICollection<MicroserviceServer> MicroserviceServers { get; set; } = new List<MicroserviceServer>();
}
