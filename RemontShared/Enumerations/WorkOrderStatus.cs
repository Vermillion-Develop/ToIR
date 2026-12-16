using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum WorkOrderStatus
{
    [PgName("создана")]
    Created,
    
    [PgName("назначена")]
    Meeted,

    [PgName("в работе")]
    InWork,

    [PgName("ожидает материалов")]
    IsWaitMaterials,

    [PgName("выполнена")]
    Completed,

    [PgName("закрыта")]
    Closed,

    [PgName("отменена")]
    Canceled
}
