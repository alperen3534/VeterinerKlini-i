using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api")]
public class KlinikApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public KlinikApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("hizmetler")]
    public async Task<IActionResult> Hizmetler()
    {
        var sonuc = await _context.Hizmetler
            .OrderBy(x => x.Ad)
            .Select(x => new
            {
                x.Id,
                x.Ad,
                x.SureDakika,
                x.Ucret,
                x.Aciklama
            }).ToListAsync();

        return Ok(sonuc);
    }

    [HttpGet("veterinerler")]
    public async Task<IActionResult> Veterinerler(int? hizmetId)
    {
        var sorgu = _context.Veterinerler.AsQueryable();

        if (hizmetId.HasValue)
        {
            sorgu = sorgu.Where(v =>
                _context.VeterinerHizmetleri.Any(h =>
                    h.VeterinerId == v.Id &&
                    h.HizmetId == hizmetId.Value));
        }

        var sonuc = await sorgu
            .OrderBy(x => x.Ad)
            .Select(x => new
            {
                x.Id,
                x.Ad,
                x.Soyad,
                x.Uzmanlik
            }).ToListAsync();

        return Ok(sonuc);
    }

    [HttpGet("musaitlik")]
    public async Task<IActionResult> Musaitlik(
        int hizmetId, DateTime? tarih)
    {
        if (!tarih.HasValue ||
            tarih.Value.Date < DateTime.Today ||
            tarih.Value.Date >= DateTime.MaxValue.Date)
            return BadRequest("Gecerli bir tarih giriniz.");

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);

        if (hizmet == null)
            return NotFound("Hizmet bulunamadi.");

        if (hizmet.SureDakika <= 0)
            return BadRequest("Hizmet suresi gecersiz.");

        var gun = tarih.Value.Date;
        var ertesiGun = gun.AddDays(1);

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

        var sonuc = new List<object>();

        foreach (var saat in saatler)
        {
            var baslangic = gun.Add(
                saat.BaslangicSaati.ToTimeSpan());

            var bitis = gun.Add(
                saat.BitisSaati.ToTimeSpan());

            var uygunSaatler = new List<string>();

            for (var zaman = baslangic;
                 zaman.AddMinutes(hizmet.SureDakika) <= bitis;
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
                sonuc.Add(new
                {
                    saat.VeterinerId,
                    Veteriner = saat.Veteriner.Ad + " " +
                                saat.Veteriner.Soyad,
                    Saatler = uygunSaatler
                });
            }
        }

        return Ok(sonuc);
    }

    [Authorize(Roles = "Admin,Uye,Veteriner")]
    [HttpGet("hayvanlar/{id:int}/asilar")]
    public async Task<IActionResult> AsiGecmisi(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var hayvan = await _context.EvcilHayvanlar.FindAsync(id);

        if (hayvan == null)
            return NotFound();

        var veterinerYetkili =
            User.IsInRole("Veteriner") &&
            await _context.Randevular.AnyAsync(x =>
                x.EvcilHayvanId == id &&
                x.Veteriner.KullaniciId == userId &&
                (x.Durum == "Onaylandi" ||
                 x.Durum == "Onaylandı" ||
                 x.Durum == "Tamamlandi" ||
                 x.Durum == "Tamamlandı"));

        if (!User.IsInRole("Admin") &&
            hayvan.SahipId != userId &&
            !veterinerYetkili)
            return NotFound();

        var sonuc = await _context.AsiKayitlari
            .Where(x => x.EvcilHayvanId == id)
            .OrderByDescending(x => x.UygulamaTarihi)
            .Select(x => new
            {
                x.AsiAdi,
                x.UygulamaTarihi,
                x.SonrakiAsiTarihi,
                x.Aciklama
            }).ToListAsync();

        return Ok(sonuc);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("raporlar/hizmetler")]
    public async Task<IActionResult> HizmetRaporu()
    {
        var kayitlar = await _context.Randevular
            .Include(x => x.Hizmet)
            .ToListAsync();

        var sonuc = kayitlar
            .GroupBy(x => new
            {
                x.HizmetId,
                x.Hizmet.Ad
            })
            .Select(g => new
            {
                Hizmet = g.Key.Ad,
                RandevuSayisi = g.Count(),
                Tamamlanan = g.Count(x =>
                    x.Durum == "Tamamlandi" ||
                    x.Durum == "Tamamlandı"),
                TahminiGelir = g.Where(x =>
                    x.Durum == "Tamamlandi" ||
                    x.Durum == "Tamamlandı")
                    .Sum(x => x.Hizmet.Ucret)
            }).ToList();

        return Ok(sonuc);
    }
}
