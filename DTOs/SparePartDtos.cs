namespace CmmsBackend.DTOs;

public record SparePartResponseDto(
    int Id,
    string Name,
    string PartNumber,
    int QuantityInStock,
    int MinStockThreshold,
    bool IsLowStock
);

public record CreateSparePartDto(
    string Name,
    string PartNumber,
    int QuantityInStock,
    int MinStockThreshold
);

public record UpdateSparePartStockDto(
    int QuantityToAddOrDeduct
);
