using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class MicroserviceProject
{
    public int Id { get; set; }

    public int IdMicroservices { get; set; }

    public int IdProject { get; set; }

    public virtual Microservice IdMicroservicesNavigation { get; set; } = null!;

    public virtual Project IdProjectNavigation { get; set; } = null!;
}
