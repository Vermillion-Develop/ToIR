using System;
using System.Numerics;

namespace RemontShared.Models;

public class EquipmentStatusHistory
{
    public BigInteger? Id { get; set; }
    public int EquipmentId { get; set; }
    public int OldStatus { get; set; } // enum
    public int NewStatus { get; set; }// enum
    public int ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; }
    public string? Reason { get; set; }
}
