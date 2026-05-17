namespace Backend.Models;

public class Musteri
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public DateTime QeydiyyatTarixi { get; set; } = DateTime.UtcNow;
    public ICollection<Rezervasiya> Rezervasiyalar { get; set; } = new List<Rezervasiya>();
}
