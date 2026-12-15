using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class KlinikSorguServisi
{
    private readonly ApplicationDbContext _context;

    public KlinikSorguServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<KlinikCalismaSaati?> KlinikSaati(DayOfWeek gun)
    {
        return _context.KlinikCalismaSaatleri
            .FirstOrDefaultAsync(x => x.Gun == gun && x.Acik);
    }

    public Task<List<HizmetDto>> Hizmetler()
    {
        return _context.Hizmetler
            .OrderBy(x => x.Ad)
            .Select(x => new HizmetDto(x.Id, x.Ad, x.SureDakika, x.Ucret, x.Aciklama))
            .ToListAsync();
    }

    public async Task<(List<MusaitlikDto>? Veri, string? Hata, bool Bulunamadi)> Musaitlik(
        int hizmetId, DateTime? tarih)
    {
        if (!tarih.HasValue ||
            tarih.Value.Date < DateTime.Today ||
            tarih.Value.Date >= DateTime.MaxValue.Date)
            return (null, "Gecerli bir tarih giriniz.", false);

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);

        if (hizmet == null)
            return (null, "Hizmet bulunamadi.", true);

        if (hizmet.SureDakika <= 0)
            return (null, "Hizmet suresi gecersiz.", false);

        var gun = tarih.Value.Date;
        var ertesiGun = gun.AddDays(1);
        var klinikSaati = await KlinikSaati(gun.DayOfWeek);

        if (klinikSaati == null)
            return (new List<MusaitlikDto>(), null, false);

        var klinikBaslangic = gun.Add(klinikSaati.BaslangicSaati.ToTimeSpan());
        var klinikBitis = gun.Add(klinikSaati.BitisSaati.ToTimeSpan());

        var saatler = await _context.VeterinerMusaitlikleri
            .Include(x => x.Veteriner)
            .Where(x => x.Gun == gun.DayOfWeek &&
                _context.VeterinerHizmetleri.Any(h =>
                    h.VeterinerId == x.VeterinerId &&
                    h.HizmetId == hizmetId))
            .ToListAsync();

        var randevular = await _context.Randevular
            .Where(x =>
                x.BaslangicTarihi < ertesiGun &&
                x.BitisTarihi > gun &&
                (x.Durum == "Bekliyor" ||
                 x.Durum == "Onaylandi" ||
                 x.Durum == "Onaylandı"))
            .ToListAsync();

        var sonuc = new List<MusaitlikDto>();

        foreach (var saat in saatler)
        {
            var baslangic = gun.Add(
                saat.BaslangicSaati.ToTimeSpan());

            var bitis = gun.Add(
                saat.BitisSaati.ToTimeSpan());

            if (baslangic < klinikBaslangic)
                baslangic = klinikBaslangic;
            if (bitis > klinikBitis)
                bitis = klinikBitis;

            var uygunSaatler = new List<string>();

            for (var zaman = baslangic;
                 (bitis - zaman).TotalMinutes >= hizmet.SureDakika;
                 zaman = zaman.AddMinutes(15))
            {
                var son = zaman.AddMinutes(hizmet.SureDakika);

                var dolu = randevular.Any(r =>
                    r.VeterinerId == saat.VeterinerId &&
                    zaman < r.BitisTarihi &&
                    son > r.BaslangicTarihi);

                if (!dolu && zaman > DateTime.Now)
                    uygunSaatler.Add(zaman.ToString("HH:mm"));
            }

            if (uygunSaatler.Any())
            {
                sonuc.Add(new MusaitlikDto(saat.VeterinerId,
                    saat.Veteriner.Ad + " " + saat.Veteriner.Soyad, uygunSaatler));
            }
        }

        return (sonuc, null, false);
    }

    public async Task<List<AsiDto>?> AsiGecmisi(int id, ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (userId == null)
            return null;

        var hayvan = await _context.EvcilHayvanlar.FindAsync(id);

        if (hayvan == null)
            return null;

        var veterinerYetkili =
            user.IsInRole("Veteriner") &&
            await _context.Randevular.AnyAsync(x =>
                x.EvcilHayvanId == id &&
                x.Veteriner.KullaniciId == userId &&
                (x.Durum == "Onaylandi" ||
                 x.Durum == "Onaylandı" ||
                 x.Durum == "Tamamlandi" ||
                 x.Durum == "Tamamlandı"));

        if (!user.IsInRole("Admin") &&
            hayvan.SahipId != userId &&
            !veterinerYetkili)
            return null;

        var sonuc = await _context.AsiKayitlari
            .Where(x => x.EvcilHayvanId == id)
            .OrderByDescending(x => x.UygulamaTarihi)
            .Select(x => new AsiDto(x.AsiAdi, x.UygulamaTarihi, x.SonrakiAsiTarihi, x.Aciklama)).ToListAsync();

        return sonuc;
    }

}
