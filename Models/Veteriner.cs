using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

[Index(nameof(KullaniciId), IsUnique = true)]
public class Veteriner
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Uzmanlik { get; set; } = string.Empty;

    [Phone]
    public string? Telefon { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public string? KullaniciId { get; set; }

    public IdentityUser? Kullanici { get; set; }
}
 
