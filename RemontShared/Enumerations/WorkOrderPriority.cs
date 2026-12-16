using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum WorkOrderPriority
{
    [PgName("низкий")]
    Low,
    
    [PgName("средний")]
    Medium,

    [PgName("высокий")]
    High,

    [PgName("критический")]
    Critical
}
