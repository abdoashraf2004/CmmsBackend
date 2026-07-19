using CmmsBackend.Data;
using CmmsBackend.DTOs;
using CmmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CmmsBackend.Services;

public interface IAssetService
{
    Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync();
    Task<AssetResponseDto?> GetAssetByIdAsync(int id);
    Task<AssetResponseDto> CreateAssetAsync(CreateAssetDto dto);
    Task<AssetResponseDto?> UpdateAssetAsync(int id, UpdateAssetDto dto);
    Task<bool> DeleteAssetAsync(int id);
}

public class AssetService : IAssetService
{
    private readonly CmmsDbContext _context;

    public AssetService(CmmsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync()
    {
        var assets = await _context.Assets.AsNoTracking().ToListAsync();
        return assets.Select(MapToResponseDto);
    }

    public async Task<AssetResponseDto?> GetAssetByIdAsync(int id)
    {
        var asset = await _context.Assets.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return asset == null ? null : MapToResponseDto(asset);
    }

    public async Task<AssetResponseDto> CreateAssetAsync(CreateAssetDto dto)
    {
        var asset = new Asset
        {
            Name = dto.Name,
            SerialNumber = dto.SerialNumber,
            Location = dto.Location,
            Status = dto.Status,
            PurchaseDate = dto.PurchaseDate,
            NextMaintenanceDate = dto.NextMaintenanceDate
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        return MapToResponseDto(asset);
    }

    public async Task<AssetResponseDto?> UpdateAssetAsync(int id, UpdateAssetDto dto)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return null;

        asset.Name = dto.Name;
        asset.SerialNumber = dto.SerialNumber;
        asset.Location = dto.Location;
        asset.Status = dto.Status;
        asset.NextMaintenanceDate = dto.NextMaintenanceDate;

        await _context.SaveChangesAsync();

        return MapToResponseDto(asset);
    }

    public async Task<bool> DeleteAssetAsync(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return false;

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return true;
    }

    private static AssetResponseDto MapToResponseDto(Asset asset) =>
        new(
            asset.Id,
            asset.Name,
            asset.SerialNumber,
            asset.Location,
            asset.Status,
            asset.PurchaseDate,
            asset.NextMaintenanceDate
        );
}
