using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum AuditActionType
{
    [PgName("create")]
    Create,
    [PgName("update")]
    Update,
    [PgName("delete")]
    Delete,
    [PgName("status_change")]
    StatusChange
}
