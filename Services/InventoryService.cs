using CmmsBackend.Data;
using CmmsBackend.DTOs;
using CmmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CmmsBackend.Services;

public interface IInventoryService
{
    Task<IEnumerable<SparePartResponseDto>> GetAllPartsAsync();
    Task<SparePartResponseDto?> GetPartByIdAsync(int id);
    Task<SparePartResponseDto> CreatePartAsync(CreateSparePartDto dto);
    Task<SparePartResponseDto?> UpdateStockAsync(int id, int quantityChange);
    Task<bool> DeletePartAsync(int id);
}

public class InventoryService : IInventoryService
{
    private readonly CmmsDbContext _context;

    public InventoryService(CmmsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SparePartResponseDto>> GetAllPartsAsync()
    {
        var parts = await _context.SpareParts.AsNoTracking().ToListAsync();
        return parts.Select(MapToResponseDto);
    }

    public async Task<SparePartResponseDto?> GetPartByIdAsync(int id)
    {
        var part = await _context.SpareParts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return part == null ? null : MapToResponseDto(part);
    }

    public async Task<SparePartResponseDto> CreatePartAsync(CreateSparePartDto dto)
    {
        var part = new SparePart
        {
            Name = dto.Name,
            PartNumber = dto.PartNumber,
            QuantityInStock = dto.QuantityInStock,
            MinStockThreshold = dto.MinStockThreshold
        };

        _context.SpareParts.Add(part);
        await _context.SaveChangesAsync();

        return MapToResponseDto(part);
    }

    public async Task<SparePartResponseDto?> UpdateStockAsync(int id, int quantityChange)
    {
        var part = await _context.SpareParts.FindAsync(id);
        if (part == null) return null;

        // Prevent negative stock
        if (part.QuantityInStock + quantityChange < 0)
        {
            throw new InvalidOperationException("Stock level cannot drop below zero.");
        }

        part.QuantityInStock += quantityChange;
        await _context.SaveChangesAsync();

        return MapToResponseDto(part);
    }

    public async Task<bool> DeletePartAsync(int id)
    {
        var part = await _context.SpareParts.FindAsync(id);
        if (part == null) return false;

        _context.SpareParts.Remove(part);
        await _context.SaveChangesAsync();
        return true;
    }

    private static SparePartResponseDto MapToResponseDto(SparePart part) =>
        new(
            part.Id,
            part.Name,
            part.PartNumber,
            part.QuantityInStock,
            part.MinStockThreshold,
            part.QuantityInStock <= part.MinStockThreshold
        );
}
