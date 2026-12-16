using System;
using System.Numerics;
using System.Text.Json;

namespace RemontShared.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? EntityType { get; set; }
    public BigInteger EntityId { get; set; }
    public int Action { get; set; }//Заменить на enum
    public JsonDocument? OldValues { get; set; }
    public JsonDocument? NewValues { get; set; }
    public DateTime? CreatedAt { get; set; }
}
