using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner,Uye")]
public class RandevuController : Controller
{
    private readonly ApplicationDbContext _context;

    public RandevuController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Forbid();

        var sorgu = _context.Randevular
            .Include(x => x.EvcilHayvan)
            .Include(x => x.Veteriner)
            .Include(x => x.Hizmet)
            .AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            var veterinerMi = User.IsInRole("Veteriner");
            var uyeMi = User.IsInRole("Uye");

            sorgu = sorgu.Where(x =>
                (veterinerMi && x.Veteriner.KullaniciId == userId) ||
                (uyeMi && x.EvcilHayvan.SahipId == userId));
        }

        return View(await sorgu
            .OrderByDescending(x => x.BaslangicTarihi)
            .ToListAsync());
    }

    private async Task FormHazirla()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var hayvanlar = await _context.EvcilHayvanlar
            .Where(x => x.SahipId == userId)
            .ToListAsync();

        var veterinerler = await _context.Veterinerler
            .Select(x => new
            {
                x.Id,
                AdSoyad = x.Ad + " " + x.Soyad
            }).ToListAsync();

        ViewBag.Hayvanlar = new SelectList(
            hayvanlar, "Id", "Ad");

        ViewBag.Veterinerler = new SelectList(
            veterinerler, "Id", "AdSoyad");

        ViewBag.Hizmetler = new SelectList(
            await _context.Hizmetler.ToListAsync(), "Id", "Ad");
    }

    [HttpGet]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Create()
    {
        await FormHazirla();

        return View(new RandevuViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "Uye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RandevuViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Forbid();

        using var transaction = await _context.Database.BeginTransactionAsync();

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(x =>
                x.Id == model.EvcilHayvanId &&
                x.SahipId == userId);

        if (hayvan == null)
            ModelState.AddModelError("EvcilHayvanId",
                "Gecerli bir hayvan seciniz.");

        var hizmet = await _context.Hizmetler
            .FindAsync(model.HizmetId);

        if (hizmet == null)
            ModelState.AddModelError("HizmetId",
                "Gecerli bir hizmet seciniz.");

        var uygunVeteriner = await _context.VeterinerHizmetleri
            .AnyAsync(x =>
                x.VeterinerId == model.VeterinerId &&
                x.HizmetId == model.HizmetId);

        if (!uygunVeteriner)
            ModelState.AddModelError("VeterinerId",
                "Secilen veteriner bu hizmeti vermemektedir.");

        if (model.BaslangicTarihi.HasValue &&
            model.BaslangicTarihi.Value <= DateTime.Now)
        {
            ModelState.AddModelError("BaslangicTarihi",
                "Randevu tarihi gelecekte olmalidir.");
        }

        if (!ModelState.IsValid || hizmet == null)
        {
            await FormHazirla();
            return View(model);
        }

        if (model.BaslangicTarihi!.Value >
            DateTime.MaxValue.AddMinutes(-hizmet.SureDakika))
        {
            ModelState.AddModelError("BaslangicTarihi",
                "Gecersiz randevu tarihi.");

            await FormHazirla();
            return View(model);
        }

                var hata = await UygunlukKontrol(
            model.VeterinerId,
            model.EvcilHayvanId,
            model.BaslangicTarihi!.Value,
            model.BaslangicTarihi.Value.AddMinutes(hizmet.SureDakika));

        if (hata != null)
        {
            ModelState.AddModelError("", hata);
            await FormHazirla();
            return View(model);
        }

        var randevu = new Randevu
        {
            EvcilHayvanId = model.EvcilHayvanId,
            VeterinerId = model.VeterinerId,
            HizmetId = model.HizmetId,
            BaslangicTarihi = model.BaslangicTarihi.Value,
            BitisTarihi = model.BaslangicTarihi.Value
                .AddMinutes(hizmet.SureDakika),
            Durum = "Bekliyor",
            Not = model.Not
        };

        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> UygunlukKontrol(
        int veterinerId, int hayvanId,
        DateTime baslangic, DateTime bitis, int haricId = 0)
    {
        if (baslangic.Date != bitis.Date)
            return "Randevu ayni gun icinde tamamlanmalidir.";

        var saat = await _context.VeterinerMusaitlikleri
            .FirstOrDefaultAsync(x =>
                x.VeterinerId == veterinerId &&
                x.Gun == baslangic.DayOfWeek);

        if (saat == null ||
            TimeOnly.FromDateTime(baslangic) < saat.BaslangicSaati ||
            TimeOnly.FromDateTime(bitis) > saat.BitisSaati)
            return "Veteriner bu saatlerde musait degildir.";

        var cakisma = await _context.Randevular.AnyAsync(x =>
            x.Id != haricId &&
            (x.VeterinerId == veterinerId ||
             x.EvcilHayvanId == hayvanId) &&
            (x.Durum == "Bekliyor" ||
             x.Durum == "Onaylandi" ||
             x.Durum == "Onaylandı") &&
            baslangic < x.BitisTarihi &&
            bitis > x.BaslangicTarihi);

        if (cakisma)
            return "Secilen saat mevcut bir randevu ile cakisiyor.";

        return null;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, string durum)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        using var transaction =
            await _context.Database.BeginTransactionAsync();

        var randevu = await _context.Randevular
            .Include(x => x.Veteriner)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (randevu == null)
            return NotFound();

        if (!User.IsInRole("Admin") &&
            (userId == null || randevu.Veteriner.KullaniciId != userId))
            return Forbid();

        if (durum == "Onaylandi" || durum == "Reddedildi")
        {
            if (randevu.Durum != "Bekliyor")
                return BadRequest();

            if (durum == "Onaylandi")
            {
                if (randevu.BaslangicTarihi <= DateTime.Now)
                {
                    TempData["Hata"] = "Gecmis randevu onaylanamaz.";
                    return RedirectToAction(nameof(Index));
                }

                var uygunHizmet = await _context.VeterinerHizmetleri
                    .AnyAsync(x => x.VeterinerId == randevu.VeterinerId &&
                                   x.HizmetId == randevu.HizmetId);

                var hata = await UygunlukKontrol(
                    randevu.VeterinerId,
                    randevu.EvcilHayvanId,
                    randevu.BaslangicTarihi,
                    randevu.BitisTarihi,
                    randevu.Id);

                if (!uygunHizmet || hata != null)
                {
                    TempData["Hata"] = hata ?? "Hizmet artik uygun degil.";
                    return RedirectToAction(nameof(Index));
                }
            }
        }
        else if (durum == "Tamamlandi")
        {
            if (randevu.Durum != "Onaylandi" &&
                randevu.Durum != "Onaylandı")
                return BadRequest();

            if (randevu.BitisTarihi > DateTime.Now)
            {
                TempData["Hata"] = "Randevu henuz bitmedi.";
                return RedirectToAction(nameof(Index));
            }
        }
        else
        {
            return BadRequest();
        }

        randevu.Durum = durum;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectToAction(nameof(Index));
    }
}

