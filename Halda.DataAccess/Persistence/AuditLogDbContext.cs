using Halda.Core.Models.Audit;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Persistence
{
    public class AuditLogDbContext : DbContext
    {
        public AuditLogDbContext(DbContextOptions<AuditLogDbContext> options) : base(options) { }

        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Ignore(e => e.Company);
                entity.Ignore(e => e.CompanyId);
                
            });
        }
    }
}