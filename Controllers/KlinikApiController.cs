using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api")]
public class KlinikApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly KlinikSorguServisi _sorguServisi;

    public KlinikApiController(ApplicationDbContext context, KlinikSorguServisi sorguServisi)
    {
        _context = context;
        _sorguServisi = sorguServisi;
    }

    [HttpGet("hizmetler")]
    public async Task<IActionResult> Hizmetler()
    {
        return Ok(await _sorguServisi.Hizmetler());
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
            .Select(x => new VeterinerDto(x.Id, x.Ad, x.Soyad, x.Uzmanlik)).ToListAsync();

        return Ok(sonuc);
    }

    [HttpGet("musaitlik")]
    public async Task<IActionResult> Musaitlik(int hizmetId, DateTime? tarih)
    {
        var sonuc = await _sorguServisi.Musaitlik(hizmetId, tarih);
        if (sonuc.Hata != null)
            return sonuc.Bulunamadi ? NotFound(sonuc.Hata) : BadRequest(sonuc.Hata);

        return Ok(sonuc.Veri);
    }

    [Authorize(Roles = "Admin,Uye,Veteriner")]
    [HttpGet("hayvanlar/{id:int}/asilar")]
    public async Task<IActionResult> AsiGecmisi(int id)
    {
        var sonuc = await _sorguServisi.AsiGecmisi(id, User);
        if (sonuc == null)
            return NotFound();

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
            .Select(g => new HizmetRaporDto(
                g.Key.Ad,
                g.Count(),
                g.Count(x => x.Durum == "Tamamlandi" || x.Durum == "Tamamlandı"),
                g.Where(x => x.Durum == "Tamamlandi" || x.Durum == "Tamamlandı")
                    .Sum(x => x.Ucret ?? 0m),
                g.Count(x => (x.Durum == "Tamamlandi" || x.Durum == "Tamamlandı")
                    && x.Ucret == null))).ToList();

        return Ok(sonuc);
    }
}
