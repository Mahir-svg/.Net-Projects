using System;
using System.Collections.Generic;
using DataLayerAPI.EF.Tables;
using Microsoft.EntityFrameworkCore;

namespace DataLayerAPI.EF;

public partial class ZeroHungerContext : DbContext
{
    public ZeroHungerContext()
    {
    }

    public ZeroHungerContext(DbContextOptions<ZeroHungerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CollectRequest> CollectRequests { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Resturant> Resturants { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DbCon");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CollectRequest>(entity =>
        {
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CreateTIme");
            entity.Property(e => e.FoodDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaxPreserveTime).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.CollectRequests)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CollectRequests_Employees");

            entity.HasOne(d => d.Resturant).WithMany(p => p.CollectRequests)
                .HasForeignKey(d => d.ResturantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CollectRequests_CollectRequests");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Resturant>(entity =>
        {
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ContactNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
