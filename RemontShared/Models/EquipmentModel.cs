using System;

namespace RemontShared.Models;

public class EquipmentModel
{
    public int Id { get; set; }
    public int ManufacturerId { get; set; }
    required public string Name { get; set; }
    public int? EquipmentTypeId { get; set; }
}
