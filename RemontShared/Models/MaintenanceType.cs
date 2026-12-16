using System;

namespace RemontShared.Models;

public class MaintenanceType
{
    public int Id { get; set; }
    required public string Code { get; set; }
    required public string Name { get; set; }
    public string? Description { get; set; }
    public int PeriodValue { get; set; }
    public int PeriodUnit { get; set; }//enum
    public decimal PlannedDurationHours { get; set; }
    public bool RequiresStop { get; set; }
    public bool IsActive { get; set; }
}
