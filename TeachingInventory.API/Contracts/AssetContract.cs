using System.Text.Json.Serialization;
using TeachingInventory.Domain.Model;

namespace TeachingInventory.API.Contracts;

public sealed record AssetRequest(
    string? InventoryNumber,
    string? Name,
    [property: JsonRequired] AssetCategory Category,
    [property: JsonRequired] AssetStatus Status,
    [property: JsonRequired] Guid RoomId,
    string? Notes);

public sealed record AssetResponse(Guid Id, string InventoryNumber, string Name, AssetCategory Category,
    AssetStatus Status, Guid RoomId, string Notes)
{
    public static AssetResponse FromModel(Asset asset) =>
        new(asset.Id, asset.InventoryNumber, asset.Name, asset.Category, asset.Status, asset.RoomId, asset.Notes);
}
