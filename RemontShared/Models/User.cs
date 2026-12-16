using System;

namespace RemontShared.Models;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int? WorkshopId { get; set; }
    required public string Email { get; set; }
    required public string Phone { get; set; }
    required public string LastName { get; set; }
    required public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    required public string PasswordHash { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool IsActive { get; set; }
}
