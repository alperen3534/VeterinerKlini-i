using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class RandevuServisi
{
    private readonly ApplicationDbContext _context;

    public RandevuServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    // MVC ve MCP ayni randevu kurallarini kullanir.
    public async Task<string?> Olustur(string userId, RandevuViewModel model)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        if (!await _context.EvcilHayvanlar.AnyAsync(x =>
            x.Id == model.EvcilHayvanId && x.SahipId == userId))
            return "Gecerli bir hayvan seciniz.";

        var hizmet = await _context.Hizmetler.FindAsync(model.HizmetId);
        if (hizmet == null || hizmet.SureDakika <= 0)
            return "Gecerli bir hizmet seciniz.";

        if (!await _context.VeterinerHizmetleri.AnyAsync(x =>
            x.VeterinerId == model.VeterinerId && x.HizmetId == model.HizmetId))
            return "Secilen veteriner bu hizmeti vermemektedir.";

        if (!model.BaslangicTarihi.HasValue ||
            model.BaslangicTarihi.Value <= DateTime.Now ||
            model.BaslangicTarihi.Value > DateTime.MaxValue.AddMinutes(-hizmet.SureDakika))
            return "Gecerli ve gelecekte bir randevu tarihi seciniz.";

        if (model.Not?.Length > 500)
            return "Randevu notu en fazla 500 karakter olabilir.";

        var baslangic = model.BaslangicTarihi.Value;
        var bitis = baslangic.AddMinutes(hizmet.SureDakika);

        var hata = await UygunlukKontrol(
            model.VeterinerId, model.EvcilHayvanId, baslangic, bitis);

        if (hata != null)
            return hata;

        _context.Randevular.Add(new Randevu
        {
            EvcilHayvanId = model.EvcilHayvanId,
            VeterinerId = model.VeterinerId,
            HizmetId = model.HizmetId,
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Durum = "Bekliyor",
            Not = model.Not
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return null;
    }

    public async Task<string?> UygunlukKontrol(
        int veterinerId, int hayvanId,
        DateTime baslangic, DateTime bitis, int haricId = 0)
    {
        if (bitis <= baslangic)
            return "Randevu suresi gecersiz.";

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

}
