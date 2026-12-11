using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

    private async Task FormHazirla(int hayvanId, int? id)
    {
        ViewBag.HayvanId = hayvanId;
        ViewBag.KayitId = id;

        var veterinerler = await YetkiliVeterinerler(hayvanId)
            .Select(x => new
            {
                x.Id,
                AdSoyad = x.Ad + " " + x.Soyad
            }).ToListAsync();

        ViewBag.Veterinerler = new SelectList(
            veterinerler, "Id", "AdSoyad");
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Kaydet(int hayvanId, int? id)
    {
        if (!await _context.EvcilHayvanlar.AnyAsync(x => x.Id == hayvanId)
            || !await YetkiliVeterinerler(hayvanId).AnyAsync())
            return NotFound();

        await FormHazirla(hayvanId, id);

        if (id == null)
            return View("Form", new MuayeneKaydiViewModel
            {
                MuayeneTarihi = DateTime.Today
            });

        var kayit = await _context.MuayeneKayitlari
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.EvcilHayvanId == hayvanId);

        if (kayit == null ||
            !await YetkiliVeterinerler(hayvanId)
                .AnyAsync(x => x.Id == kayit.VeterinerId))
            return NotFound();

        return View("Form", new MuayeneKaydiViewModel
        {
            VeterinerId = kayit.VeterinerId,
            MuayeneTarihi = kayit.MuayeneTarihi,
            Teshis = kayit.Teshis,
            Tedavi = kayit.Tedavi,
            Not = kayit.Not
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veteriner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(
        int hayvanId, int? id, MuayeneKaydiViewModel model)
    {
        if (!await _context.EvcilHayvanlar.AnyAsync(x => x.Id == hayvanId)
            || !await YetkiliVeterinerler(hayvanId).AnyAsync())
            return NotFound();

        if (!await YetkiliVeterinerler(hayvanId)
            .AnyAsync(x => x.Id == model.VeterinerId))
            ModelState.AddModelError("VeterinerId",
                "Gecerli veteriner seciniz.");

        if (model.MuayeneTarihi > DateTime.Today)
            ModelState.AddModelError("MuayeneTarihi",
                "Muayene tarihi gelecekte olamaz.");

        MuayeneKaydi? kayit = null;

        if (id != null)
        {
            kayit = await _context.MuayeneKayitlari
                .FirstOrDefaultAsync(x =>
                    x.Id == id && x.EvcilHayvanId == hayvanId);

            if (kayit == null ||
                !await YetkiliVeterinerler(hayvanId)
                    .AnyAsync(x => x.Id == kayit.VeterinerId))
                return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await FormHazirla(hayvanId, id);
            return View("Form", model);
        }

        if (kayit == null)
        {
            kayit = new MuayeneKaydi
            {
                EvcilHayvanId = hayvanId
            };

            _context.MuayeneKayitlari.Add(kayit);
        }

        kayit.VeterinerId = model.VeterinerId;
        kayit.MuayeneTarihi = model.MuayeneTarihi!.Value;
        kayit.Teshis = model.Teshis;
        kayit.Tedavi = model.Tedavi;
        kayit.Not = model.Not;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { hayvanId });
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
