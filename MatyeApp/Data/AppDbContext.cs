using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MatyeApp.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Master> Masters { get; set; }

    public virtual DbSet<MasterCallback> MasterCallbacks { get; set; }

    public virtual DbSet<MasterService> MasterServices { get; set; }

    public virtual DbSet<QualificationRequest> QualificationRequests { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCallback> ServiceCallbacks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Matye;Username=postgres;Password=12345");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Customers_pkey");

            entity.HasIndex(e => e.UserId, "Customers_UserId_key").IsUnique();

            entity.Property(e => e.Balance)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0");

            entity.HasOne(d => d.User).WithOne(p => p.Customer)
                .HasForeignKey<Customer>(d => d.UserId)
                .HasConstraintName("Customers_UserId_fkey");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Masters_pkey");

            entity.HasIndex(e => e.UserId, "Masters_UserId_key").IsUnique();

            entity.HasOne(d => d.User).WithOne(p => p.Master)
                .HasForeignKey<Master>(d => d.UserId)
                .HasConstraintName("Masters_UserId_fkey");
        });

        modelBuilder.Entity<MasterCallback>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("MasterCallbacks_pkey");

            entity.HasOne(d => d.Master).WithMany(p => p.MasterCallbacks)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("MasterCallbacks_MasterId_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.MasterCallbacks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("MasterCallbacks_UserId_fkey");
        });

        modelBuilder.Entity<MasterService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("MasterServices_pkey");

            entity.HasOne(d => d.Master).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("MasterServices_MasterId_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("MasterServices_ServiceId_fkey");
        });

        modelBuilder.Entity<QualificationRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("QualificationRequests_pkey");

            entity.HasOne(d => d.Master).WithMany(p => p.QualificationRequests)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("QualificationRequests_MasterId_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Roles_pkey");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Services_pkey");

            entity.Property(e => e.ChangeTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<ServiceCallback>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ServiceCallbacks_pkey");

            entity.HasOne(d => d.User).WithMany(p => p.ServiceCallbacks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("ServiceCallbacks_UserId_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Users_pkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("Users_RoleId_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
