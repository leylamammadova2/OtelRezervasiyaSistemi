using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class RezervasyaService
{
    private readonly AppDbContext _context;
    public RezervasyaService(AppDbContext context) { _context = context; }

    public async Task<List<RezervasyaResponseDto>> GetAllAsync()
    {
        return await _context.Rezervasiyalar
            .Include(r => r.Musteri)
            .Include(r => r.Otaq).ThenInclude(o => o.Otel)
            .Select(r => new RezervasyaResponseDto
            {
                Id = r.Id,
                MusteriAd = r.Musteri.Ad + " " + r.Musteri.Soyad,
                OtaqNomresi = r.Otaq.OtaqNomresi,
                OtelAd = r.Otaq.Otel.Ad,
                GirisTarixi = r.GirisTarixi,
                CixisTarixi = r.CixisTarixi,
                UmumliQiymet = r.UmumliQiymet,
                Status = r.Status
            }).ToListAsync();
    }

    public async Task<Rezervasiya> CreateAsync(RezervasyaCreateDto dto)
    {
        var otaq = await _context.Otaqlar.FindAsync(dto.OtaqId)
            ?? throw new Exception("Otaq tapilmadi");

        if (!otaq.MovcudMu)
            throw new Exception("Bu otaq hal-hazirda movcud deyil");

        int geceSayi = (dto.CixisTarixi - dto.GirisTarixi).Days;
        if (geceSayi <= 0) throw new Exception("Tarix araligi yanlisdir");

        var rezervasiya = new Rezervasiya
        {
            MusteriId = dto.MusteriId,
            OtaqId = dto.OtaqId,
            GirisTarixi = dto.GirisTarixi,
            CixisTarixi = dto.CixisTarixi,
            UmumliQiymet = otaq.QiymetPerGece * geceSayi,
            Qeyd = dto.Qeyd
        };

        _context.Rezervasiyalar.Add(rezervasiya);
        await _context.SaveChangesAsync();
        return rezervasiya;
    }

    public async Task<bool> LegvEtAsync(int id)
    {
        var r = await _context.Rezervasiyalar.FindAsync(id);
        if (r == null) return false;
        r.Status = "Legv edildi";
        await _context.SaveChangesAsync();
        return true;
    }
}
