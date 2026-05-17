namespace Backend.Models;

public class Rezervasiya
{
    public int Id { get; set; }
    public int MusteriId { get; set; }
    public int OtaqId { get; set; }
    public DateTime GirisTarixi { get; set; }
    public DateTime CixisTarixi { get; set; }
    public decimal UmumliQiymet { get; set; }
    public string Status { get; set; } = "Gozlenilir";
    public string? Qeyd { get; set; }
    public DateTime YaradilmaTarixi { get; set; } = DateTime.UtcNow;
    public Musteri Musteri { get; set; } = null!;
    public Otaq Otaq { get; set; } = null!;
}
