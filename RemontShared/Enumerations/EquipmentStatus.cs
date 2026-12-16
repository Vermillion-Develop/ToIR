using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum EquipmentStatus
{
    [PgName("в работе")]
    InWork,
    [PgName("в ремонте")]
    InRepair,
    [PgName("в простое")]
    InIdle,
    [PgName("выведено из эксплуатации")]
    Decommissioned

}
