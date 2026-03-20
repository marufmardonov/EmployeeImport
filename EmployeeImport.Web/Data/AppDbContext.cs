using EmployeeImport.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImport.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                // Mapping the table name explicitly
                entity.ToTable("Employees");

                // PayrollNumber is the unique key here
                entity.HasIndex(e => e.PayrollNumber).IsUnique();

                entity.Property(e => e.PayrollNumber).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Forenames).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Surname).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Telephone).HasMaxLength(30);
                entity.Property(e => e.Mobile).HasMaxLength(30);
                entity.Property(e => e.Address).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Address2).HasMaxLength(200);
                entity.Property(e => e.Postcode).HasMaxLength(10).IsRequired();
                entity.Property(e => e.EmailHome).HasMaxLength(150);

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
