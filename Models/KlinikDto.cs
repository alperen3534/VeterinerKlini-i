namespace VeterinerKlinigi.Models;

public record HizmetDto(int Id, string Ad, int SureDakika, decimal Ucret, string? Aciklama);
public record VeterinerDto(int Id, string Ad, string Soyad, string Uzmanlik);
public record MusaitlikDto(int VeterinerId, string Veteriner, List<string> Saatler);
public record AsiDto(string AsiAdi, DateTime UygulamaTarihi, DateTime? SonrakiAsiTarihi, string? Aciklama);
public record HizmetRaporDto(string Hizmet, int RandevuSayisi, int Tamamlanan, decimal KayitliCiro, int UcretiBilinmeyenTamamlanan);
