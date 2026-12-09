using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinerController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Veterinerler.ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new Veteriner());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Ad,Soyad,Uzmanlik,Telefon,Email")] Veteriner veteriner)
    {
        if (!ModelState.IsValid)
            return View("Form", veteriner);

        _context.Veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
            return NotFound();

        return View("Form", veteriner);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Ad,Soyad,Uzmanlik,Telefon,Email")] Veteriner model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View("Form", model);

        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
            return NotFound();

        veteriner.Ad = model.Ad;
        veteriner.Soyad = model.Soyad;
        veteriner.Uzmanlik = model.Uzmanlik;
        veteriner.Telefon = model.Telefon;
        veteriner.Email = model.Email;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
            return NotFound();

        if (await _context.Randevular.AnyAsync(r => r.VeterinerId == id)
            || await _context.MuayeneKayitlari.AnyAsync(m => m.VeterinerId == id))
        {
            TempData["Hata"] = "Kayitlari bulunan veteriner silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Veterinerler.Remove(veteriner);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
