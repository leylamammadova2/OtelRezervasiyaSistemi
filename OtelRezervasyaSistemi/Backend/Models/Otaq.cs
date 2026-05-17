namespace Backend.Models;

public class Otaq
{
    public int Id { get; set; }
    public int OtelId { get; set; }
    public string OtaqNomresi { get; set; } = string.Empty;
    public string Tipi { get; set; } = string.Empty;
    public decimal QiymetPerGece { get; set; }
    public int NeferSayi { get; set; }
    public bool MovcudMu { get; set; } = true;
    public string? Aciklama { get; set; }
    public Otel Otel { get; set; } = null!;
    public ICollection<Rezervasiya> Rezervasiyalar { get; set; } = new List<Rezervasiya>();
}
