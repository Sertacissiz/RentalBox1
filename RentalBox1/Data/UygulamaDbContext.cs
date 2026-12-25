using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentalBox1.Models;

namespace RentalBox1.Data
{
    public class UygulamaDbContext : IdentityDbContext<ApplicationUser>
    {
        public UygulamaDbContext(
            DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        public DbSet<AracBilgileri> Araclar { get; set; }
        public DbSet<YakitTuru> YakitTurleri { get; set; }
        public DbSet<VitesTuru> VitesTurleri { get; set; }
        public DbSet<KasaTipi> KasaTipleri { get; set; }
        public DbSet<Kiralama> Kiralamalar { get; set; }

        public DbSet<KiralamaDurumu> KiralamaDurumlari { get; set; }
    }
}