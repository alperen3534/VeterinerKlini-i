using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class MuayeneKaydiViewModel
{
    public int VeterinerId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? MuayeneTarihi { get; set; }

    [Required]
    [StringLength(500)]
    public string Teshis { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Tedavi { get; set; }

    [StringLength(500)]
    public string? Not { get; set; }
}
