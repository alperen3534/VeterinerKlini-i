using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

[Index(nameof(RandevuId), IsUnique = true)]
public class MuayeneKaydi
{
    public int Id { get; set; }

    public int? RandevuId { get; set; }
    public Randevu? Randevu { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; } = null!;

    public DateTime MuayeneTarihi { get; set; }

    [Required]
    [StringLength(500)]
    public string Teshis { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Tedavi { get; set; }

    [StringLength(500)]
    public string? Not { get; set; }
}