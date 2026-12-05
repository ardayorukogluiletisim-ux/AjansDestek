using AjansDestek.Models;
using Microsoft.EntityFrameworkCore;

namespace AjansDestek.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        public DbSet<TeklifTalebi> TeklifTalepleri { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TeklifTalebi>()
                .HasIndex(t => t.TakipKodu)
                .IsUnique();
        }

        public DbSet<TalepNotu> TalepNotlari { get; set; }

       
    }
}