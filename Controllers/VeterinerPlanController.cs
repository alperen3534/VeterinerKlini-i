using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerPlanController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinerPlanController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
            return NotFound();

        ViewBag.Hizmetler = await _context.Hizmetler.ToListAsync();

        ViewBag.SeciliHizmetler = await _context.VeterinerHizmetleri
            .Where(x => x.VeterinerId == id)
            .Select(x => x.HizmetId)
            .ToListAsync();

        ViewBag.Musaitlikler = await _context.VeterinerMusaitlikleri
            .Where(x => x.VeterinerId == id)
            .OrderBy(x => x.Gun)
            .ToListAsync();

        return View(veteriner);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HizmetKaydet(int id, int[] hizmetIds)
    {
        if (!await _context.Veterinerler.AnyAsync(x => x.Id == id))
            return NotFound();

        var secilen = hizmetIds.Distinct().ToList();

        var gecerli = await _context.Hizmetler
            .Where(x => secilen.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync();

        if (!ModelState.IsValid || gecerli.Count != secilen.Count)
            return BadRequest();

        var mevcut = await _context.VeterinerHizmetleri
            .Where(x => x.VeterinerId == id)
            .ToListAsync();

        _context.VeterinerHizmetleri.RemoveRange(
            mevcut.Where(x => !secilen.Contains(x.HizmetId)));

        foreach (var hizmetId in secilen)
        {
            if (!mevcut.Any(x => x.HizmetId == hizmetId))
            {
                _context.VeterinerHizmetleri.Add(new VeterinerHizmet
                {
                    VeterinerId = id,
                    HizmetId = hizmetId
                });
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaatKaydet(
        int id, DayOfWeek gun,
        TimeOnly? baslangic, TimeOnly? bitis)
    {
        if (!await _context.Veterinerler.AnyAsync(x => x.Id == id))
            return NotFound();

        if (!ModelState.IsValid || !Enum.IsDefined(gun)
            || baslangic == null || bitis == null
            || baslangic.Value >= bitis.Value)
        {
            TempData["Hata"] = "Gecerli bir saat araligi giriniz.";
            return RedirectToAction(nameof(Index), new { id });
        }

        var kayit = await _context.VeterinerMusaitlikleri
            .FirstOrDefaultAsync(x => x.VeterinerId == id
                && x.Gun == gun);

        if (kayit == null)
        {
            kayit = new VeterinerMusaitlik
            {
                VeterinerId = id,
                Gun = gun
            };

            _context.VeterinerMusaitlikleri.Add(kayit);
        }

        kayit.BaslangicSaati = baslangic.Value;
        kayit.BitisSaati = bitis.Value;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaatSil(int id, int kayitId)
    {
        var kayit = await _context.VeterinerMusaitlikleri
            .FirstOrDefaultAsync(x => x.Id == kayitId
                && x.VeterinerId == id);

        if (kayit == null)
            return NotFound();

        _context.VeterinerMusaitlikleri.Remove(kayit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id });
    }
}
