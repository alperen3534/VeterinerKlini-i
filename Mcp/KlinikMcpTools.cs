using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public static class KlinikMcpTools
{
    [McpServerTool(Name = "hizmetleri_listele")]
    [Description("Klinikte verilen hizmetleri listeler.")]
    public static async Task<string> HizmetleriListele(KlinikSorguServisi servis)
    {
        return JsonSerializer.Serialize(await servis.Hizmetler());
    }

    [McpServerTool(Name = "uygun_saatleri_listele")]
    [Description("Hizmet ve tarihe gore uygun randevu saatlerini listeler.")]
    public static async Task<string> UygunSaatler(
        KlinikSorguServisi servis, int hizmetId, string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
            return "Tarih yyyy-MM-dd formatinda olmalidir.";

        var sonuc = await servis.Musaitlik(hizmetId, gun);
        return sonuc.Hata ?? JsonSerializer.Serialize(sonuc.Veri);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Yetkili kullaniciya hayvanin asi gecmisini gosterir.")]
    public static async Task<string> AsiTakvimi(
        KlinikSorguServisi servis, ClaimsPrincipal? user, int hayvanId)
    {
        if (user?.Identity?.IsAuthenticated != true)
            return "Giris yapmalisiniz.";

        var sonuc = await servis.AsiGecmisi(hayvanId, user);
        return sonuc == null
            ? "Kayit bulunamadi veya erisim yetkiniz yok."
            : JsonSerializer.Serialize(sonuc);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Uyenin kendi hayvani icin randevu olusturur.")]
    public static async Task<string> RandevuOlustur(
        RandevuServisi servis, ClaimsPrincipal? user,
        int hayvanId, int veterinerId, int hizmetId, string tarih, bool onay)
    {
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (user?.Identity?.IsAuthenticated != true || user.IsInRole("Uye") != true || userId == null)
            return "Uye hesabi gereklidir.";

        if (!onay)
            return "Randevu olusturmak icin kullanici onayi gereklidir.";

        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
            return "Gecersiz tarih formati.";

        var hata = await servis.Olustur(userId, new RandevuViewModel
        {
            EvcilHayvanId = hayvanId,
            VeterinerId = veterinerId,
            HizmetId = hizmetId,
            BaslangicTarihi = zaman
        });

        return hata ?? "Randevu olusturuldu. Onay bekliyor.";
    }
}
