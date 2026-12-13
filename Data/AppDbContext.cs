using AkilliKontratPlatformu.Models;
using Microsoft.EntityFrameworkCore;

namespace AkilliKontratPlatformu.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractAuditLog> AuditLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Uygulamanın çalıştığı klasörde otomatik olarak 'kontratlar.db' dosyasını oluşturur
            optionsBuilder.UseSqlite("Data Source=kontratlar.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1 Sözleşme -> Çoklu Denetim Kaydı (One-to-Many İlişki)
            modelBuilder.Entity<ContractAuditLog>()
                .HasOne(log => log.Contract)
                .WithMany(c => c.DenetimGecmisi)
                .HasForeignKey(log => log.ContractId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}