using Microsoft.EntityFrameworkCore;
using sinavornegiferhatkivancmat.Models;

namespace sinavornegiferhatkivancmat.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Profil> Profiller { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed Admin User
            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                KullaniciAdi = "admin",
                Sifre = "admin123", // Gerçek projelerde şifreler hash'lenmelidir.
                Rol = "Admin"
            });
        }
    }
}
