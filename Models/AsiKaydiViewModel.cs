using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class AsiKaydiViewModel
{
    [Required]
    [StringLength(100)]
    public string AsiAdi { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime? UygulamaTarihi { get; set; }

    [DataType(DataType.Date)]
    public DateTime? SonrakiAsiTarihi { get; set; }

    [StringLength(500)]
    public string? Aciklama { get; set; }
}
