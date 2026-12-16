using System;

namespace RemontShared.Models;

public class Material
{
    public int Id { get; set; }
    required public string Sku { get; set; }
    required public string Name { get; set; }
    required public string Unit { get; set; }
    public decimal StockQty { get; set; }
    public decimal MinStockQty { get; set; }
    public string? StorageCell { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Supplier { get; set; }
}
