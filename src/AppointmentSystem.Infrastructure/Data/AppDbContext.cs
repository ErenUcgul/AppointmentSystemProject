using Microsoft.EntityFrameworkCore;
using AppointmentSystem.Domain.Entities;
using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<AppointmentHistory> AppointmentHistories => Set<AppointmentHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.RequestedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            
            entity.HasOne(e => e.Branch)
                  .WithMany(b => b.Appointments)
                  .HasForeignKey(e => e.BranchId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AppointmentHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ChangedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Comment).HasMaxLength(500);
            
            entity.HasOne(e => e.Appointment)
                  .WithMany(a => a.History)
                  .HasForeignKey(e => e.AppointmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>().HasData(
            new Branch { Id = 1, Name = "Kadıköy Şubesi", Location = "Kadıköy, İstanbul", IsActive = true },
            new Branch { Id = 2, Name = "Beşiktaş Şubesi", Location = "Beşiktaş, İstanbul", IsActive = true },
            new Branch { Id = 3, Name = "Şişli Şubesi", Location = "Şişli, İstanbul", IsActive = true },
            new Branch { Id = 4, Name = "Üsküdar Şubesi", Location = "Üsküdar, İstanbul", IsActive = true },
            new Branch { Id = 5, Name = "Bakırköy Şubesi", Location = "Bakırköy, İstanbul", IsActive = true }
        );

        var now = DateTime.UtcNow;
        modelBuilder.Entity<Appointment>().HasData(
            new Appointment
            {
                Id = 1,
                Title = "Genel Kontrol",
                Description = "Yıllık genel sağlık kontrolü",
                BranchId = 1,
                RequestDate = now.AddDays(5).Date,
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                Status = AppointmentStatus.Pending,
                RequestedBy = "user1",
                CreatedAt = now.AddDays(-2)
            },
            new Appointment
            {
                Id = 2,
                Title = "Diş Muayenesi",
                Description = "Rutin diş kontrolü",
                BranchId = 2,
                RequestDate = now.AddDays(7).Date,
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(15, 0, 0),
                Status = AppointmentStatus.Approved,
                RequestedBy = "user1",
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-1),
                UpdatedBy = "admin"
            },
            new Appointment
            {
                Id = 3,
                Title = "Göz Kontrolü",
                Description = "Görme testleri",
                BranchId = 3,
                RequestDate = now.AddDays(10).Date,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0),
                Status = AppointmentStatus.Pending,
                RequestedBy = "user1",
                CreatedAt = now.AddDays(-1)
            }
        );
    }
}