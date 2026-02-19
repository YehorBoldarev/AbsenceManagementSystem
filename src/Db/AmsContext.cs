using AbsenceManagementSystem.src.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace AbsenceManagementSystem.src.Db;

public class AmsContext : DbContext
{
    public DbSet<EmployeeModel> Employees {get; set;}
    public DbSet<LeaveModel> Leaves {get; set;}

    public AmsContext(DbContextOptions<AmsContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EmployeeModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
        });

        modelBuilder.Entity<LeaveModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LeaveType).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.HasOne(d => d.Employee)
                .WithMany(p => p.Leaves)
                .HasForeignKey(e => e.EmployeeId)
                .IsRequired();
        });
    }
}