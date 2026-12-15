using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class KlinikController : Controller
{
    private readonly ApplicationDbContext _context;

    public KlinikController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.KlinikCalismaSaatleri.ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(int id, bool acik,
        TimeOnly? baslangic, TimeOnly? bitis)
    {
        var saat = await _context.KlinikCalismaSaatleri.FindAsync(id);
        if (saat == null)
            return NotFound();

        if (!ModelState.IsValid || !baslangic.HasValue || !bitis.HasValue ||
            baslangic.Value >= bitis.Value)
        {
            TempData["Hata"] = "Geçerli bir çalışma aralığı giriniz.";
            return RedirectToAction(nameof(Index));
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        var simdi = DateTime.Now;
        var aktifRandevular = await _context.Randevular
            .Where(r => r.BitisTarihi > simdi &&
                (r.Durum == "Bekliyor" || r.Durum == "Onaylandi" || r.Durum == "Onaylandı"))
            .ToListAsync();

        if (aktifRandevular.Any(r => r.BaslangicTarihi.DayOfWeek == saat.Gun &&
            (!acik || TimeOnly.FromDateTime(r.BaslangicTarihi) < baslangic.Value ||
                TimeOnly.FromDateTime(r.BitisTarihi) > bitis.Value)))
        {
            TempData["Hata"] = "Aktif randevular yeni çalışma saatlerinin dışında kalıyor.";
            return RedirectToAction(nameof(Index));
        }

        saat.Acik = acik;
        saat.BaslangicSaati = baslangic.Value;
        saat.BitisSaati = bitis.Value;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Basari"] = "Çalışma saatleri kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
