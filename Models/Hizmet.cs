using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int SureDakika { get; set; }

    [Range(0, 1000000)]
    public decimal Ucret { get; set; }

    [StringLength(500)]
    public string? Aciklama { get; set; }
}