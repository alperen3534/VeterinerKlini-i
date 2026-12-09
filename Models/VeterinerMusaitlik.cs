using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

[Index(nameof(VeterinerId), nameof(Gun), IsUnique = true)]
public class VeterinerMusaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; } = null!;

    public DayOfWeek Gun { get; set; }

    public TimeOnly BaslangicSaati { get; set; }

    public TimeOnly BitisSaati { get; set; }
}
