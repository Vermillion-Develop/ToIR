using System;
using Microsoft.EntityFrameworkCore;
using RemontShared.Models;

namespace RemontBackground.Data;

public class AppDataContext :DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) {}

     public DbSet<AuditLog> AuditLogs {get; set;}
     public DbSet<Brigade> Brigades {get; set;}
     public DbSet<BrigadeMember> BrigadeMembers {get; set;}
     public DbSet<Equipment> Equipments {get; set;}
     public DbSet<EquipmentModel> EquipmentModels {get; set;}
     public DbSet<EquipmentStatusHistory> EquipStatusesHistory {get; set;}
     public DbSet<EquipmentType> EquipmentTypes {get; set;}
     public DbSet<EquipmentTypeMaintenanceNorm> EquipmentTypeMaintenanceNorms {get; set;}
     public DbSet<MaintenanceSchedule> MaintenanceSchedules {get; set;}
     public DbSet<MaintenanceType> MaintenanceTypes {get; set;}
     public DbSet<Manufacturer> Manufacturers {get; set;}
     public DbSet<Material> Materials {get; set;}
     public DbSet<Role> Roles {get; set;}
     public DbSet<User> Users {get; set;}
     public DbSet<WorkOrder> WorkOrders {get; set;}
     public DbSet<WorkOrderMaterial> WorkOrderMaterials {get; set;}
     public DbSet<WorkOrderStatusHistory> WorkOrderStatusesHistory {get; set;}
     public DbSet<Workshop> Workshops {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("toir");
        modelBuilder.Entity<AuditLog>().ToTable("audit_log");
        modelBuilder.Entity<Brigade>().ToTable("brigades");
        modelBuilder.Entity<BrigadeMember>().ToTable("brigade_members").HasKey(x => new { x.BrigadeId, x.UserId });
        modelBuilder.Entity<Equipment>().ToTable("equipment");
        modelBuilder.Entity<EquipmentModel>().ToTable("equipment_models");
        modelBuilder.Entity<EquipmentStatusHistory>().ToTable("equipment_status_history");
        modelBuilder.Entity<EquipmentTypeMaintenanceNorm>().ToTable("equipment_type_maintenance_norms").HasKey(x => new { x.EquipmentTypeId, x.MaintenanceTypeId });
        modelBuilder.Entity<EquipmentType>().ToTable("equipment_types");
        modelBuilder.Entity<MaintenanceSchedule>().ToTable("maintenance_schedule");
        modelBuilder.Entity<MaintenanceType>().ToTable("maintenance_types");
        modelBuilder.Entity<Manufacturer>().ToTable("manufacturers");
        modelBuilder.Entity<Material>().ToTable("materials");
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<WorkOrderMaterial>().ToTable("work_order_materials");
        modelBuilder.Entity<WorkOrderStatusHistory>().ToTable("work_order_status_history");
        modelBuilder.Entity<WorkOrder>().ToTable("work_orders");
        modelBuilder.Entity<Workshop>().ToTable("workshops");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(x => x.OldValues).HasColumnType("jsonb");
            entity.Property(x => x.NewValues).HasColumnType("jsonb");
        });
    } 
}
