namespace Backend.DTOs;

public class RezervasyaCreateDto
{
    public int MusteriId { get; set; }
    public int OtaqId { get; set; }
    public DateTime GirisTarixi { get; set; }
    public DateTime CixisTarixi { get; set; }
    public string? Qeyd { get; set; }
}

public class RezervasyaResponseDto
{
    public int Id { get; set; }
    public string MusteriAd { get; set; } = string.Empty;
    public string OtaqNomresi { get; set; } = string.Empty;
    public string OtelAd { get; set; } = string.Empty;
    public DateTime GirisTarixi { get; set; }
    public DateTime CixisTarixi { get; set; }
    public decimal UmumliQiymet { get; set; }
    public string Status { get; set; } = string.Empty;
}
