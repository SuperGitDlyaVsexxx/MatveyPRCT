using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APIStanki.Models;

public partial class MachineAccountingContext : DbContext
{
    public MachineAccountingContext()
    {
    }

    public MachineAccountingContext(DbContextOptions<MachineAccountingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Defect> Defects { get; set; }

    public virtual DbSet<Downtime> Downtimes { get; set; }

    public virtual DbSet<Machine> Machines { get; set; }

    public virtual DbSet<OeeReport> OeeReports { get; set; }

    public virtual DbSet<Operation> Operations { get; set; }

    public virtual DbSet<Operator> Operators { get; set; }

    public virtual DbSet<Part> Parts { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Repair> Repairs { get; set; }

    public virtual DbSet<RepairType> RepairTypes { get; set; }

    public virtual DbSet<Sensor> Sensors { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<WorkSession> WorkSessions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= localhost\\SQLEXPRESS;Database= MachineAccounting;Trusted_Connection=True; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Brand__3213E83FB2642E84");

            entity.ToTable("Brand");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasDefaultValue("new")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Defect>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Defects__3213E83F0ECC86F5");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DefectType)
                .HasMaxLength(100)
                .HasColumnName("defect_type");
            entity.Property(e => e.MachineId).HasColumnName("machine_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Machine).WithMany(p => p.Defects)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("FK__Defects__machine__693CA210");
        });

        modelBuilder.Entity<Downtime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Downtime__3213E83F3AAE36E2");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DurationMin).HasColumnName("duration_min");
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .HasColumnName("reason");
            entity.Property(e => e.SessionId).HasColumnName("session_id");

            entity.HasOne(d => d.Session).WithMany(p => p.Downtimes)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("FK__Downtimes__sessi__6A30C649");
        });

        modelBuilder.Entity<Machine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Machines__3213E83F07AB336F");

            entity.HasIndex(e => e.SerialNumber, "UQ__Machines__BED14FEE1BF7CA71").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.PowerKW)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("power_kW");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .HasColumnName("serial_number");
            entity.Property(e => e.StatusActive).HasColumnName("status_active");
            entity.Property(e => e.YearOfManufacture).HasColumnName("year_of_manufacture");

            entity.HasOne(d => d.Brand).WithMany(p => p.Machines)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__Machines__brand___6B24EA82");
        });

        modelBuilder.Entity<OeeReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OEE_Repo__3213E83F1D10D07F");

            entity.ToTable("OEE_Reports");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AvailabilityPercentage)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("availability_percentage");
            entity.Property(e => e.MachineId).HasColumnName("machine_id");
            entity.Property(e => e.OverallOee)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("overall_oee");
            entity.Property(e => e.PerformancePercentage)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("performance_percentage");
            entity.Property(e => e.QualityPercentage)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("quality_percentage");
            entity.Property(e => e.ReportDate).HasColumnName("report_date");

            entity.HasOne(d => d.Machine).WithMany(p => p.OeeReports)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("FK__OEE_Repor__machi__6C190EBB");
        });

        modelBuilder.Entity<Operation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Operatio__3213E83F0CDF8F18");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PartId).HasColumnName("part_id");

            entity.HasOne(d => d.Part).WithMany(p => p.Operations)
                .HasForeignKey(d => d.PartId)
                .HasConstraintName("FK__Operation__part___6D0D32F4");
        });

        modelBuilder.Entity<Operator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Operator__3213E83FEF38015B");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(100)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(100)
                .HasColumnName("patronymic");
            entity.Property(e => e.PostId).HasColumnName("post_id");
            entity.Property(e => e.Surname)
                .HasMaxLength(100)
                .HasColumnName("surname");

            entity.HasOne(d => d.Post).WithMany(p => p.Operators)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("FK__Operators__post___6E01572D");
        });

        modelBuilder.Entity<Part>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Parts__3213E83F86DD7763");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Material)
                .HasMaxLength(50)
                .HasColumnName("material");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Specification)
                .HasMaxLength(255)
                .HasColumnName("specification");
            entity.Property(e => e.StandardTimeMin).HasColumnName("standard_time_min");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Post__3213E83F82A2B623");

            entity.ToTable("Post");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasDefaultValue("new")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Repair>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Repairs__3213E83F492B5216");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cost)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cost");
            entity.Property(e => e.DefectsId).HasColumnName("defects_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.RepairTypeId).HasColumnName("repair_type_id");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.TechnicianId).HasColumnName("technician_id");

            entity.HasOne(d => d.Defects).WithMany(p => p.Repairs)
                .HasForeignKey(d => d.DefectsId)
                .HasConstraintName("FK__Repairs__defects__6EF57B66");

            entity.HasOne(d => d.RepairType).WithMany(p => p.Repairs)
                .HasForeignKey(d => d.RepairTypeId)
                .HasConstraintName("FK__Repairs__repair___6FE99F9F");

            entity.HasOne(d => d.Status).WithMany(p => p.Repairs)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK__Repairs__status___70DDC3D8");

            entity.HasOne(d => d.Technician).WithMany(p => p.Repairs)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("FK__Repairs__technic__71D1E811");
        });

        modelBuilder.Entity<RepairType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Repair_t__3213E83F42F5A0D5");

            entity.ToTable("Repair_type");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasDefaultValue("new")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Sensor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sensors__3213E83FCB2DAD97");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MachineId).HasColumnName("machine_id");
            entity.Property(e => e.NormalMax)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("normal_max");
            entity.Property(e => e.NormalMin)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("normal_min");
            entity.Property(e => e.SensorType)
                .HasMaxLength(50)
                .HasColumnName("sensor_type");

            entity.HasOne(d => d.Machine).WithMany(p => p.Sensors)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("FK__Sensors__machine__72C60C4A");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Status__3213E83FC98E9005");

            entity.ToTable("Status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasDefaultValue("new")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tasks__3213E83F38333EE8");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActualEnd)
                .HasColumnType("datetime")
                .HasColumnName("actual_end");
            entity.Property(e => e.ActualQuantity).HasColumnName("actual_quantity");
            entity.Property(e => e.ActualStart)
                .HasColumnType("datetime")
                .HasColumnName("actual_start");
            entity.Property(e => e.MachineId).HasColumnName("machine_id");
            entity.Property(e => e.OperationId).HasColumnName("operation_id");
            entity.Property(e => e.OperatorId).HasColumnName("operator_id");
            entity.Property(e => e.PlannedEnd)
                .HasColumnType("datetime")
                .HasColumnName("planned_end");
            entity.Property(e => e.PlannedQuantity).HasColumnName("planned_quantity");
            entity.Property(e => e.PlannedStart)
                .HasColumnType("datetime")
                .HasColumnName("planned_start");

            entity.HasOne(d => d.Machine).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("FK__Tasks__machine_i__73BA3083");

            entity.HasOne(d => d.Operation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.OperationId)
                .HasConstraintName("FK__Tasks__operation__74AE54BC");

            entity.HasOne(d => d.Operator).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.OperatorId)
                .HasConstraintName("FK__Tasks__operator___75A278F5");
        });

        modelBuilder.Entity<WorkSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Work_Ses__3213E83F08E96F37");

            entity.ToTable("Work_Sessions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LoadPercentage)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("load_percentage");
            entity.Property(e => e.PartsProduced).HasColumnName("parts_produced");
            entity.Property(e => e.TaskId).HasColumnName("task_id");
            entity.Property(e => e.WorkingTimeMin).HasColumnName("working_time_min");

            entity.HasOne(d => d.Task).WithMany(p => p.WorkSessions)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK__Work_Sess__task___76969D2E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
