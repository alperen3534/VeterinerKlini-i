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

        return RedirectToAction(nameof(Index));
    }
}
