using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class ServiceLog
{
    public long Id { get; set; }

    public string? Inputbody { get; set; }

    public string? Outputbody { get; set; }

    public string? Inputheder { get; set; }

    public string? Outputheder { get; set; }

    public string? Url { get; set; }

    public string? Message { get; set; }

    public string? StatusCode { get; set; }

    public string? Token { get; set; }

    public string? Fingerprint { get; set; }

    public int? RealmId { get; set; }

    public int? TenantId { get; set; }

    public int? ServiceId { get; set; }

    public string? Realmname { get; set; }

    public string? Tenantname { get; set; }

    public string? Servicename { get; set; }

    public long? Datetime { get; set; }
}
