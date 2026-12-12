using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class RandevuViewModel
{
    [Range(1, int.MaxValue)]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue)]
    public int VeterinerId { get; set; }

    [Range(1, int.MaxValue)]
    public int HizmetId { get; set; }

    [Required]
    public DateTime? BaslangicTarihi { get; set; }

    [StringLength(500)]
    public string? Not { get; set; }
}
