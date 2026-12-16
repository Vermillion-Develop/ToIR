using NpgsqlTypes;

namespace RemontShared.Enumerations;

public enum PeriodUnitType
{
    [PgName("days")]
    Days,
    [PgName("moto_hours")]
    MotoHours

}
