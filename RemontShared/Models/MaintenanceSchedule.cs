using System;

namespace RemontShared.Models;

public class MaintenanceSchedule
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public int MaintenanceTypeId { get; set; }
    public int? AssignedBrigadeId { get; set; }
    public DateOnly PlannedDate { get; set; }
    public decimal? PlannedMeterValue { get; set; }
    public int Status { get; set; }//enum
    public string? CancelReason { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
