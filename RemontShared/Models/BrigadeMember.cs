using System;

namespace RemontShared.Models;

public class BrigadeMember
{
    public int? BrigadeId { get; set; }
    public int? UserId { get; set; }
    public bool? IsLead { get; set; }
    public DateTime? JoinedAt { get; set; }
}
