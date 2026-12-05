using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string AsiAdi { get; set; } = string.Empty;

    [Required]
    public DateTime UygulamaTarihi { get; set; }

    public DateTime? SonrakiAsiTarihi { get; set; }

    [StringLength(500)]
    public string? Aciklama { get; set; }
}