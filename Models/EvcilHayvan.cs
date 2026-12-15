using Microsoft.AspNetCore.Identity;

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Tur { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Irk { get; set; }

    public DateTime DogumTarihi { get; set; }

    public double? Kilo { get; set; }

    [Required]
    [StringLength(20)]
    public string Cinsiyet { get; set; } = string.Empty;

   [Required]
public string SahipId { get; set; } = string.Empty;

public IdentityUser Sahip { get; set; } = null!;
}
