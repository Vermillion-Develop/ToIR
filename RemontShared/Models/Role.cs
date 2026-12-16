using System;

namespace RemontShared.Models;

public class Role
{
    public int Id { get; set; }
    required public string Code { get; set; }
    required public string Name { get; set; }
    public string? Description { get; set; }
}
