using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class MicroserviceServer
{
    public int Id { get; set; }

    public int IdMicroservices { get; set; }

    public int IdServer { get; set; }

    public virtual Microservice IdMicroservicesNavigation { get; set; } = null!;

    public virtual Server IdServerNavigation { get; set; } = null!;
}
