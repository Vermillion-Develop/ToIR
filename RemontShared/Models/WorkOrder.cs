using System;

namespace RemontShared.Models;

public class WorkOrder
{
    public int Id { get; set; }
    required public string OrderNumber { get; set; }
    public int OrderType { get; set; }//enum
    public int Priority { get; set; }//enum
    public int Status { get; set; }//ecum
    public int EquipmentId { get; set; }
    public int? ScheduleId { get; set; }
    public int? MaintenanceTypeId { get; set; }
    public int MasterId { get; set; }
    public int? BrigadeId { get; set; }
    required public string Description { get; set; }
    public string? FailureReason { get; set; }
    public string? CompletionReport { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PlannedStartAt { get; set; }
    public DateTime? PlannedEndAt { get; set; }
    public DateTime? ActualStartAt { get; set; }
    public DateTime? ActualEndAt { get; set; }
    public decimal? DowntimeHours { get; set; }
}
