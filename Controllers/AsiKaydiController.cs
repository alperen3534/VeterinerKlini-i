using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner,Uye")]
public class AsiKaydiController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsiKaydiController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task<bool> Yazabilir(int hayvanId)
    {
        if (User.IsInRole("Admin"))
            return true;

        if (!User.IsInRole("Veteriner"))
            return false;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return false;

        return await _context.Randevular.AnyAsync(x =>
            x.EvcilHayvanId == hayvanId &&
            x.Veteriner.KullaniciId == userId &&
            (x.Durum == "Onaylandi" ||
             x.Durum == "Onaylandı" ||
             x.Durum == "Tamamlandi" ||
             x.Durum == "Tamamlandı"));
    }

    public async Task<IActionResult> Index(int hayvanId)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(hayvanId);

        if (hayvan == null)
            return NotFound();

        var yazabilir = await Yazabilir(hayvanId);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!yazabilir && hayvan.SahipId != userId)
            return NotFound();

        ViewBag.HayvanId = hayvanId;
        ViewBag.HayvanAdi = hayvan.Ad;
        ViewBag.Yazabilir = yazabilir;

        var kayitlar = await _context.AsiKayitlari
            .Where(x => x.EvcilHayvanId == hayvanId)
            .OrderByDescending(x => x.UygulamaTarihi)
            .ToListAsync();

        return View(kayitlar);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Kaydet(int hayvanId, int? id)
    {
        if (!await Yazabilir(hayvanId) ||
            !await _context.EvcilHayvanlar.AnyAsync(x => x.Id == hayvanId))
            return NotFound();

        ViewBag.HayvanId = hayvanId;
        ViewBag.KayitId = id;

        if (id == null)
            return View("Form", new AsiKaydiViewModel
            {
                UygulamaTarihi = DateTime.Today
            });

        var kayit = await _context.AsiKayitlari
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.EvcilHayvanId == hayvanId);

        if (kayit == null)
            return NotFound();

        return View("Form", new AsiKaydiViewModel
        {
            AsiAdi = kayit.AsiAdi,
            UygulamaTarihi = kayit.UygulamaTarihi,
            SonrakiAsiTarihi = kayit.SonrakiAsiTarihi,
            Aciklama = kayit.Aciklama
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(
        int hayvanId, int? id, AsiKaydiViewModel model)
    {
        if (!await Yazabilir(hayvanId) ||
            !await _context.EvcilHayvanlar.AnyAsync(x => x.Id == hayvanId))
            return NotFound();

        ViewBag.HayvanId = hayvanId;
        ViewBag.KayitId = id;

        if (model.UygulamaTarihi > DateTime.Today)
            ModelState.AddModelError("UygulamaTarihi",
                "Uygulama tarihi gelecekte olamaz.");

        if (model.SonrakiAsiTarihi.HasValue &&
            model.UygulamaTarihi.HasValue &&
            model.SonrakiAsiTarihi < model.UygulamaTarihi)
            ModelState.AddModelError("SonrakiAsiTarihi",
                "Sonraki asi tarihi uygulama tarihinden once olamaz.");

        if (!ModelState.IsValid)
            return View("Form", model);

        AsiKaydi kayit;

        if (id == null)
        {
            kayit = new AsiKaydi
            {
                EvcilHayvanId = hayvanId
            };

            _context.AsiKayitlari.Add(kayit);
        }
        else
        {
            var mevcut = await _context.AsiKayitlari
                .FirstOrDefaultAsync(x =>
                    x.Id == id && x.EvcilHayvanId == hayvanId);

            if (mevcut == null)
                return NotFound();

            kayit = mevcut;
        }

        kayit.AsiAdi = model.AsiAdi;
        kayit.UygulamaTarihi = model.UygulamaTarihi!.Value;
        kayit.SonrakiAsiTarihi = model.SonrakiAsiTarihi;
        kayit.Aciklama = model.Aciklama;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { hayvanId });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int hayvanId, int id)
    {
        var kayit = await _context.AsiKayitlari
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.EvcilHayvanId == hayvanId);

        if (kayit == null)
            return NotFound();

        _context.AsiKayitlari.Remove(kayit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { hayvanId });
    }
}
