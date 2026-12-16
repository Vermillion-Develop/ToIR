using System;
using Microsoft.EntityFrameworkCore;

namespace RemontBackground.Data;

public class AppDataContext :DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) {}

    // public DbSet<> zaglush {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    } 
}
