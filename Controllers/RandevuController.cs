using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner,Uye")]
public class RandevuController : Controller
{
    private readonly ApplicationDbContext _context;

    private readonly RandevuServisi _randevuServisi;

    public RandevuController(ApplicationDbContext context, RandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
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

        if (!ModelState.IsValid)
        {
            await FormHazirla();
            return View(model);
        }

        var hata = await _randevuServisi.Olustur(userId, model);

        if (hata != null)
        {
            ModelState.AddModelError("", hata);
            await FormHazirla();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Uye")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Forbid();

        var randevu = await _context.Randevular.FirstOrDefaultAsync(x =>
            x.Id == id && x.EvcilHayvan.SahipId == userId && x.Durum == "Bekliyor");
        if (randevu == null) return NotFound();

        await FormHazirla();
        ViewBag.RandevuId = id;
        return View("Create", new RandevuViewModel
        {
            EvcilHayvanId = randevu.EvcilHayvanId,
            VeterinerId = randevu.VeterinerId,
            HizmetId = randevu.HizmetId,
            BaslangicTarihi = randevu.BaslangicTarihi,
            Not = randevu.Not
        });
    }

    [HttpPost]
    [Authorize(Roles = "Uye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RandevuViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Forbid();
        if (!await _context.Randevular.AnyAsync(x =>
            x.Id == id && x.EvcilHayvan.SahipId == userId && x.Durum == "Bekliyor"))
            return NotFound();

        if (ModelState.IsValid)
        {
            var hata = await _randevuServisi.Kaydet(userId, model, id);
            if (hata == null) return RedirectToAction(nameof(Index));
            ModelState.AddModelError("", hata);
        }

        await FormHazirla();
        ViewBag.RandevuId = id;
        return View("Create", model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Uye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Forbid();

        using var transaction = await _context.Database.BeginTransactionAsync();
        var randevu = await _context.Randevular.Include(x => x.EvcilHayvan)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (randevu == null ||
            (!User.IsInRole("Admin") && randevu.EvcilHayvan.SahipId != userId))
            return NotFound();

        if (randevu.Durum != "Bekliyor" && randevu.Durum != "Reddedildi")
        {
            TempData["Hata"] = "Yalnizca bekleyen veya reddedilen randevular silinebilir.";
            return RedirectToAction(nameof(Index));
        }

        _context.Randevular.Remove(randevu);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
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

                var hata = await _randevuServisi.UygunlukKontrol(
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

