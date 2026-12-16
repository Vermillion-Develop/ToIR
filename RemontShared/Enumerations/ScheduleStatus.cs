using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum ScheduleStatus
{
    [PgName("запланировано")]
    InPlanned,

    [PgName("назначено")]
    InMeeted,

    [PgName("выполняется")]
    IsDoing,

    [PgName("выполнено")]
    IsCompleted,

    [PgName("отменено")]
    IsCanceled,

    [PgName("просрочено")]
    IsOutOfData
}
