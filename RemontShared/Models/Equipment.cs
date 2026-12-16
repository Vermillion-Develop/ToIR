using System;

namespace RemontShared.Models;

public class Equipment
{
    public int Id { get; set; }
    public string? InventoryName { get; set; }
    public string? SerialNumber { get; set; }
    public string? Name { get; set; }
    public int? ModelId { get; set; }
    public int? WorkshopId { get; set; }
    public int Status { get; set; }//enum
    public DateOnly CommissionedDate { get; set; }
    public DateOnly IsServiceDate { get; set; }
    public DateOnly DecommissionedDate { get; set; }
    public DateOnly WarrantyUntil { get; set; }
    public string? PassportUrl { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
