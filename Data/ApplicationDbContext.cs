using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }

    public DbSet<VeterinerHizmet> VeterinerHizmetleri { get; set; }
    public DbSet<VeterinerMusaitlik> VeterinerMusaitlikleri { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<MuayeneKaydi> MuayeneKayitlari { get; set; }
}
