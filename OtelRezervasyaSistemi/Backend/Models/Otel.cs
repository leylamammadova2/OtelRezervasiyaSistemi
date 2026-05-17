namespace Backend.Models;

public class Otel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public int UlduzSayi { get; set; }
    public string? Aciklama { get; set; }
    public string? ShəkilUrl { get; set; }
    public DateTime YaradilmaTarixi { get; set; } = DateTime.UtcNow;
    public ICollection<Otaq> Otaqlar { get; set; } = new List<Otaq>();
}
