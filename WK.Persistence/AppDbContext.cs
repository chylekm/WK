using WK.Domain.Common;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WK.Domain.Entities;

namespace WK.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Employee>(builder =>
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Gender)
                .HasMaxLength(20)
                .HasConversion<string>();

            builder.Property(e => e.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(8);
            
            builder.HasIndex(x => x.ReferenceNumber).IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }
}
