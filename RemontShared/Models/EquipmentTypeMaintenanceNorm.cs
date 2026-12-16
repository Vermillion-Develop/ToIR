using System;

namespace RemontShared.Models;

public class EquipmentTypeMaintenanceNorm
{
    public int EquipmentTypeId { get; set; }
    public int MaintenanceTypeId { get; set; }
    public decimal MinDurationHours { get; set; }
    public decimal MaxDurationHours { get; set; }
}
