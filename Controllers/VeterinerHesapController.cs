using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerHesapController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerHesapController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(x => x.Kullanici)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (veteriner == null)
            return NotFound();

        return View(veteriner);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Esle(int id, string email)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
            return NotFound();

        if (veteriner.KullaniciId != null)
        {
            TempData["Hata"] = "Veteriner zaten bir hesaba bagli.";
            return RedirectToAction(nameof(Index), new { id });
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Hata"] = "E-posta giriniz.";
            return RedirectToAction(nameof(Index), new { id });
        }

        var user = await _userManager.FindByNameAsync(email.Trim());

        if (user == null ||
            await _userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Hata"] = "Uygun kullanici bulunamadi.";
            return RedirectToAction(nameof(Index), new { id });
        }

        if (await _context.Veterinerler.AnyAsync(
            x => x.KullaniciId == user.Id))
        {
            TempData["Hata"] = "Bu hesap baska bir veterinere bagli.";
            return RedirectToAction(nameof(Index), new { id });
        }

        using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (!await _userManager.IsInRoleAsync(user, "Veteriner"))
        {
            var result = await _userManager.AddToRoleAsync(
                user, "Veteriner");

            if (!result.Succeeded)
            {
                TempData["Hata"] = "Rol atanamadi.";
                return RedirectToAction(nameof(Index), new { id });
            }
        }

        veteriner.KullaniciId = user.Id;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Basari"] = "Veteriner hesabi eslestirildi.";

        return RedirectToAction(nameof(Index), new { id });
    }
}
