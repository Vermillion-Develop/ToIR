using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Npgsql.NameTranslation;
using RemontBackground.Data;
using RemontShared.Enumerations;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задана строка подключения DefaultConnection.");

var translator = new NpgsqlNullNameTranslator();
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);

dataSourceBuilder.MapEnum<AuditActionType>("toir.audit_action_type", translator);
dataSourceBuilder.MapEnum<EquipmentStatus>("toir.equipment_status", translator);
dataSourceBuilder.MapEnum<PeriodUnitType>("toir.period_unit_type", translator);
dataSourceBuilder.MapEnum<ScheduleStatus>("toir.schedule_status", translator);
dataSourceBuilder.MapEnum<WorkOrderPriority>("toir.work_order_priority", translator);
dataSourceBuilder.MapEnum<WorkOrderStatus>("toir.work_order_status", translator);
dataSourceBuilder.MapEnum<WorkOrderType>("toir.work_order_type", translator);

var dataSource = dataSourceBuilder.Build();
builder.Services.AddSingleton(dataSource);

builder.Services.AddDbContext<AppDataContext>(options =>
    options.UseNpgsql(dataSource, npgsqlOptions =>
    {
        npgsqlOptions.MapEnum<AuditActionType>("audit_action_type", "toir", translator);
        npgsqlOptions.MapEnum<EquipmentStatus>("equipment_status", "toir", translator);
        npgsqlOptions.MapEnum<PeriodUnitType>("period_unit_type", "toir", translator);
        npgsqlOptions.MapEnum<ScheduleStatus>("schedule_status", "toir", translator);
        npgsqlOptions.MapEnum<WorkOrderPriority>("work_order_priority", "toir", translator);
        npgsqlOptions.MapEnum<WorkOrderStatus>("work_order_status", "toir", translator);
        npgsqlOptions.MapEnum<WorkOrderType>("work_order_type", "toir", translator);
    })
    .UseSnakeCaseNamingConvention());

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.WebHost.UseUrls("http://0.0.0.0:5000");

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
