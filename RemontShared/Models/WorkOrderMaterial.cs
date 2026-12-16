using System;
using System.Numerics;

namespace RemontShared.Models;

public class WorkOrderMaterial
{
    public BigInteger Id { get; set; }
    public int WorkOrderId { get; set; }
    public int MaterialId { get; set; }
    public decimal Quantity { get; set; }
    public decimal WrittenOffPrice { get; set; }
    public int WrittenOffBy { get; set; }
    public DateTime WrittenOffAt { get; set; }
    public string? Comment { get; set; }
}
