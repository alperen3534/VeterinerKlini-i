using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class MuayeneKaydiViewModel
{
    [Required]
    [StringLength(500)]
    public string Teshis { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Tedavi { get; set; }

    [StringLength(500)]
    public string? Not { get; set; }
}
