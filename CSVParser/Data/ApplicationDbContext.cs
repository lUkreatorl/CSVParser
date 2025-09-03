using CSVParser.Models;
using Microsoft.EntityFrameworkCore;

namespace CSVParser.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

        public DbSet<Contact> Contacts => Set<Contact>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.Property(p => p.Salary).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Phone).HasMaxLength(50);
            });
        }
    }
}
