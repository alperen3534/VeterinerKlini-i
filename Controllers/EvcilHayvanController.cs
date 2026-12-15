using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Uye")]
public class EvcilHayvanController : Controller
{
    private readonly ApplicationDbContext _context;

    public EvcilHayvanController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<EvcilHayvan> ErisilebilirHayvanlar()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (User.IsInRole("Admin"))
            return _context.EvcilHayvanlar;

        return _context.EvcilHayvanlar
            .Where(x => x.SahipId == userId);
    }

    public async Task<IActionResult> Index()
    {
        var hayvanlar = await ErisilebilirHayvanlar()
            .Include(x => x.Sahip)
            .OrderBy(x => x.Ad)
            .ToListAsync();

        return View(hayvanlar);
    }

    [HttpGet]
    [Authorize(Roles = "Uye")]
    public IActionResult Create()
    {
        return View("Form", new EvcilHayvanViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "Uye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EvcilHayvanViewModel model)
    {
        TarihKontrol(model);

        if (!ModelState.IsValid)
            return View("Form", model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Forbid();

        var hayvan = new EvcilHayvan
        {
            Ad = model.Ad,
            Tur = model.Tur,
            Irk = model.Irk,
            DogumTarihi = model.DogumTarihi!.Value,
            Kilo = model.Kilo,
            Cinsiyet = model.Cinsiyet,
            SahipId = userId
        };

        _context.EvcilHayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var hayvan = await ErisilebilirHayvanlar()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (hayvan == null)
            return NotFound();

        var model = new EvcilHayvanViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            Cinsiyet = hayvan.Cinsiyet
        };

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, EvcilHayvanViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var hayvan = await ErisilebilirHayvanlar()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (hayvan == null)
            return NotFound();

        TarihKontrol(model);

        if (!ModelState.IsValid)
            return View("Form", model);

        hayvan.Ad = model.Ad;
        hayvan.Tur = model.Tur;
        hayvan.Irk = model.Irk;
        hayvan.DogumTarihi = model.DogumTarihi!.Value;
        hayvan.Kilo = model.Kilo;
        hayvan.Cinsiyet = model.Cinsiyet;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var hayvan = await ErisilebilirHayvanlar()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (hayvan == null)
            return NotFound();

        if (await _context.Randevular.AnyAsync(x => x.EvcilHayvanId == id)
            || await _context.AsiKayitlari.AnyAsync(x => x.EvcilHayvanId == id)
            || await _context.MuayeneKayitlari.AnyAsync(x => x.EvcilHayvanId == id))
        {
            TempData["Hata"] = "Kayitlari bulunan hayvan silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.EvcilHayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private void TarihKontrol(EvcilHayvanViewModel model)
    {
        if (model.DogumTarihi.HasValue &&
            model.DogumTarihi.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(model.DogumTarihi),
                "Dogum tarihi gelecekte olamaz.");
        }
    }
}



