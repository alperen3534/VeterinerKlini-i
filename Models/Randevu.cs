using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; } = null!;

    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; } = null!;

    [Required]
    public DateTime BaslangicTarihi { get; set; }

    public DateTime BitisTarihi { get; set; }

    public decimal? Ucret { get; set; }

    [StringLength(20)]
    public string Durum { get; set; } = "Bekliyor";

    [StringLength(500)]
    public string? Not { get; set; }
}