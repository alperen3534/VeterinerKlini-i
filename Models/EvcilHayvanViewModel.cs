using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class EvcilHayvanViewModel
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

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DogumTarihi { get; set; }

    [Required]
    [Range(0.01, 1000)]
    public double? Kilo { get; set; }

    [Required]
    [StringLength(20)]
    public string Cinsiyet { get; set; } = string.Empty;
}

