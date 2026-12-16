using System;

namespace RemontShared.Models;

public class Brigade
{
    public int? Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Specialization { get; set; }
    public int? WorkshopId { get; set; }
    public bool? IsActive { get; set; }
}
