using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Controllers;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public static class KlinikMcpTools
{
    [McpServerTool(Name = "hizmetleri_listele")]
    [Description("Klinikte verilen hizmetleri listeler.")]
    public static async Task<string> HizmetleriListele(
        ApplicationDbContext db)
    {
        var hizmetler = await db.Hizmetler
            .Select(x => new
            {
                x.Id,
                x.Ad,
                x.Ucret,
                x.SureDakika
            }).ToListAsync();

        return JsonSerializer.Serialize(hizmetler);
    }

    [McpServerTool(Name = "uygun_saatleri_listele")]
    [Description("Hizmet ve tarihe gore uygun randevu saatlerini listeler.")]
    public static async Task<string> UygunSaatler(
        ApplicationDbContext db,
        int hizmetId, string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var gun))
            return "Tarih yyyy-MM-dd formatinda olmalidir.";

        var api = new KlinikApiController(db);
        var sonuc = await api.Musaitlik(hizmetId, gun);

        return sonuc is ObjectResult veri
            ? JsonSerializer.Serialize(veri.Value)
            : "Sonuc bulunamadi.";
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Yetkili kullaniciya hayvanin asi gecmisini gosterir.")]
    public static async Task<string> AsiTakvimi(
        ApplicationDbContext db,
        IHttpContextAccessor accessor,
        int hayvanId)
    {
        var http = accessor.HttpContext;

        if (http?.User.Identity?.IsAuthenticated != true)
            return "Giris yapmalisiniz.";

        var api = new KlinikApiController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = http
            }
        };

        var sonuc = await api.AsiGecmisi(hayvanId);

        return sonuc is OkObjectResult veri
            ? JsonSerializer.Serialize(veri.Value)
            : "Kayit bulunamadi veya erisim yetkiniz yok.";
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Uyenin kendi hayvani icin randevu olusturur.")]
    public static async Task<string> RandevuOlustur(
        ApplicationDbContext db,
        IHttpContextAccessor accessor,
        int hayvanId, int veterinerId,
        int hizmetId, string tarih,
        bool onay)
    {
        var http = accessor.HttpContext;

        if (http == null ||
            !http.User.IsInRole("Uye"))
            return "Uye hesabi gereklidir.";

        if (!onay)
            return "Randevu olusturmak icin kullanici onayi gereklidir.";

        if (!DateTime.TryParseExact(tarih,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var zaman))
            return "Gecersiz tarih formati.";

        if (hayvanId <= 0 || veterinerId <= 0 || hizmetId <= 0)
            return "Gecersiz secim.";

        var controller = new RandevuController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = http
            }
        };

        var sonuc = await controller.Create(
            new RandevuViewModel
            {
                EvcilHayvanId = hayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                BaslangicTarihi = zaman
            });

        if (sonuc is RedirectToActionResult)
            return "Randevu olusturuldu. Onay bekliyor.";

        return "Randevu olusturulamadi. Bilgileri ve musaitligi kontrol edin.";
    }
}
