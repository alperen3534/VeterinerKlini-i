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

    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tek klinik icin haftanin yedi gununu hazirla.
        builder.Entity<KlinikCalismaSaati>().HasData(
            Enum.GetValues<DayOfWeek>().Select(gun => new KlinikCalismaSaati
            {
                Id = (int)gun + 1,
                Gun = gun,
                Acik = gun != DayOfWeek.Saturday && gun != DayOfWeek.Sunday,
                BaslangicSaati = new TimeOnly(9, 0),
                BitisSaati = new TimeOnly(18, 0)
            }));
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
