using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TrainingManagement.Models;

public partial class TrainingManagementContext : DbContext
{
    public TrainingManagementContext()
    {
    }

    public TrainingManagementContext(DbContextOptions<TrainingManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<Training> Training { get; set; }

    public virtual DbSet<TrainingEmployee> TrainingEmployees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=ACER\\SQLEXPRESS;Database=TrainingManagement;Integrated Security=True;Trusted_Connection=true;Trustservercertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11F09D710C");

            entity.ToTable("Employee");

            entity.Property(e => e.EmployeeId).ValueGeneratedNever();
            entity.Property(e => e.EmployeeEmail)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EnployeeName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Organization).WithMany(p => p.Employees)
                .HasForeignKey(d => d.OrganizationId)
                .HasConstraintName("FK__Employee__Organi__4BAC3F29");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.OrganizationId).HasName("PK__Organiza__CADB0B12D35B6C3D");

            entity.ToTable("Organization");

            entity.Property(e => e.OrganizationId).ValueGeneratedNever();
            entity.Property(e => e.OrganisationName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("PK__Training__E8D71D82FA8FB1E1");

            entity.Property(e => e.TrainingId).ValueGeneratedNever();
            entity.Property(e => e.Place).HasMaxLength(100);
            entity.Property(e => e.Purpose).HasMaxLength(250);
        });

        modelBuilder.Entity<TrainingEmployee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Training__3214EC074D5B6772");

            entity.ToTable("TrainingEmployee");

            entity.HasIndex(e => new { e.TrainingId, e.EmployeeId }, "UC_TrainingEmployee").IsUnique();

            entity.HasOne(d => d.Employee).WithMany(p => p.TrainingEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__TrainingE__Emplo__534D60F1");

            entity.HasOne(d => d.Training).WithMany(p => p.TrainingEmployees)
                .HasForeignKey(d => d.TrainingId)
                .HasConstraintName("FK__TrainingE__Train__52593CB8");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
