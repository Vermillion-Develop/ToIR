using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum WorkOrderType
{
    [PgName("плановая")]
    Plan,

    [PgName("аварийная")]
    Accident,

    [PgName("текущая")]
    Current
}
