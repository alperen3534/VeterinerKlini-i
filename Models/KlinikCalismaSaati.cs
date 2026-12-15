using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

[Index(nameof(Gun), IsUnique = true)]
public class KlinikCalismaSaati
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }
    public bool Acik { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
}
