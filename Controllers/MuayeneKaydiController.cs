using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner,Uye")]
public class MuayeneKaydiController : Controller
{
    private readonly ApplicationDbContext _context;

    public MuayeneKaydiController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Veteriner> YetkiliVeterinerler(int hayvanId)
    {
        if (User.IsInRole("Admin"))
            return _context.Veterinerler;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!User.IsInRole("Veteriner") || userId == null)
            return _context.Veterinerler.Where(x => false);

        return _context.Veterinerler.Where(v =>
            v.KullaniciId == userId &&
            _context.Randevular.Any(r =>
                r.VeterinerId == v.Id &&
                r.EvcilHayvanId == hayvanId &&
                (r.Durum == "Onaylandi" ||
                 r.Durum == "Onaylandı" ||
                 r.Durum == "Tamamlandi" ||
                 r.Durum == "Tamamlandı")));
    }

    public async Task<IActionResult> Index(int hayvanId)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(hayvanId);

        if (hayvan == null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var yazabilir = User.IsInRole("Admin") ||
            await YetkiliVeterinerler(hayvanId).AnyAsync();

        if (!yazabilir && hayvan.SahipId != userId)
            return NotFound();

        ViewBag.HayvanId = hayvanId;
        ViewBag.HayvanAdi = hayvan.Ad;
        ViewBag.Yazabilir = yazabilir;

        return View(await _context.MuayeneKayitlari
            .Include(x => x.Veteriner)
            .Where(x => x.EvcilHayvanId == hayvanId)
            .OrderByDescending(x => x.MuayeneTarihi)
            .ToListAsync());
    }

    // Sadece ilgili hekim veya admin tamamlanan randevuya not yazabilir.
    private IQueryable<Randevu> YetkiliRandevular()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sorgu = _context.Randevular.Where(x =>
            x.Durum == "Tamamlandi" || x.Durum == "Tamamlandı");

        if (User.IsInRole("Admin")) return sorgu;
        if (!User.IsInRole("Veteriner") || userId == null)
            return sorgu.Where(x => false);

        return sorgu.Where(x => x.Veteriner.KullaniciId == userId);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Kaydet(int randevuId)
    {
        var randevu = await YetkiliRandevular()
            .Include(x => x.EvcilHayvan).Include(x => x.Veteriner)
            .FirstOrDefaultAsync(x => x.Id == randevuId);
        if (randevu == null) return NotFound();

        FormHazirla(randevu);
        var kayit = await _context.MuayeneKayitlari
            .FirstOrDefaultAsync(x => x.RandevuId == randevuId);
        return View("Form", new MuayeneKaydiViewModel
        {
            Teshis = kayit?.Teshis ?? string.Empty,
            Tedavi = kayit?.Tedavi,
            Not = kayit?.Not
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(int randevuId, MuayeneKaydiViewModel model)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        var randevu = await YetkiliRandevular()
            .Include(x => x.EvcilHayvan).Include(x => x.Veteriner)
            .FirstOrDefaultAsync(x => x.Id == randevuId);
        if (randevu == null) return NotFound();

        if (!ModelState.IsValid)
        {
            FormHazirla(randevu);
            return View("Form", model);
        }

        var kayit = await _context.MuayeneKayitlari
            .FirstOrDefaultAsync(x => x.RandevuId == randevuId);
        if (kayit == null)
        {
            kayit = new MuayeneKaydi { RandevuId = randevu.Id };
            _context.MuayeneKayitlari.Add(kayit);
        }

        // Hayvan, hekim ve tarih formdan degil randevudan gelir.
        kayit.EvcilHayvanId = randevu.EvcilHayvanId;
        kayit.VeterinerId = randevu.VeterinerId;
        kayit.MuayeneTarihi = randevu.BaslangicTarihi.Date;
        kayit.Teshis = model.Teshis;
        kayit.Tedavi = model.Tedavi;
        kayit.Not = model.Not;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index), new { hayvanId = randevu.EvcilHayvanId });
    }

    private void FormHazirla(Randevu randevu)
    {
        ViewBag.RandevuId = randevu.Id;
        ViewBag.HayvanId = randevu.EvcilHayvanId;
        ViewBag.HayvanAdi = randevu.EvcilHayvan.Ad;
        ViewBag.VeterinerAdi = randevu.Veteriner.Ad + " " + randevu.Veteriner.Soyad;
        ViewBag.Tarih = randevu.BaslangicTarihi.ToString("dd.MM.yyyy HH:mm");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int hayvanId, int id)
    {
        var kayit = await _context.MuayeneKayitlari
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.EvcilHayvanId == hayvanId);

        if (kayit == null)
            return NotFound();

        _context.MuayeneKayitlari.Remove(kayit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { hayvanId });
    }
}
