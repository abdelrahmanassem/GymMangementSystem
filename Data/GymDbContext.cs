using GymManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace GymManagement.Data;

public class GymDbContext : IdentityDbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<MemberPlan> MemberPlans => Set<MemberPlan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Member
        modelBuilder.Entity<Member>(e =>
        {
            e.Property(m => m.Name).HasMaxLength(50).IsRequired();
            e.Property(m => m.Email).HasMaxLength(100).IsRequired();
            e.HasIndex(m => m.Email).IsUnique();
            e.Property(m => m.Phone).HasMaxLength(11).IsRequired();
            e.HasIndex(m => m.Phone).IsUnique();
            e.Property(m => m.JoinDate).HasDefaultValueSql("GETDATE()");
            e.OwnsOne(m => m.Address);
        });

        // Trainer
        modelBuilder.Entity<Trainer>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(50).IsRequired();
            e.Property(t => t.Email).HasMaxLength(100).IsRequired();
            e.HasIndex(t => t.Email).IsUnique();
            e.Property(t => t.Phone).HasMaxLength(11).IsRequired();
            e.HasIndex(t => t.Phone).IsUnique();
            e.Property(t => t.HireDate).HasDefaultValueSql("GETDATE()");
            e.OwnsOne(t => t.Address);
        });

        // Plan
        modelBuilder.Entity<Plan>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
            e.ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "DurationDays BETWEEN 1 AND 365"));
        });

        // Session
        modelBuilder.Entity<Session>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("CK_Session_Capacity", "Capacity BETWEEN 1 AND 25"));
            e.ToTable(t => t.HasCheckConstraint("CK_Session_Dates", "EndDate > StartDate"));
            e.HasOne(s => s.Trainer)
             .WithMany(t => t.Sessions)
             .HasForeignKey(s => s.TrainerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // MemberPlan
        modelBuilder.Entity<MemberPlan>(e =>
        {
            e.Property(mp => mp.StartDate).HasDefaultValueSql("GETDATE()");
            e.HasOne(mp => mp.Member).WithMany(m => m.MemberPlans).HasForeignKey(mp => mp.MemberId);
            e.HasOne(mp => mp.Plan).WithMany(p => p.MemberPlans).HasForeignKey(mp => mp.PlanId);
        });
    }
}