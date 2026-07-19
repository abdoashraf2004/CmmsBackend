using CmmsBackend.Models;

namespace CmmsBackend.DTOs;

public record AssetResponseDto(
    int Id,
    string Name,
    string SerialNumber,
    string Location,
    AssetStatus Status,
    DateTime PurchaseDate,
    DateTime NextMaintenanceDate
);

public record CreateAssetDto(
    string Name,
    string SerialNumber,
    string Location,
    AssetStatus Status,
    DateTime PurchaseDate,
    DateTime NextMaintenanceDate
);

public record UpdateAssetDto(
    string Name,
    string SerialNumber,
    string Location,
    AssetStatus Status,
    DateTime NextMaintenanceDate
);
