using Microsoft.EntityFrameworkCore;
using TeachingInventory.Domain.Model;
using TeachingInventory.Infrastructure.Data;

namespace TeachingInventory.Infrastructure.Repository;

public sealed class AssetRepository(InventoryDbContext context)
{
    public Task<List<Asset>> ListAsync(CancellationToken cancellationToken) =>
        context.Assets.AsNoTracking().OrderBy(asset => asset.InventoryNumber).ToListAsync(cancellationToken);

    public Task<Asset?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        context.Assets.AsNoTracking().SingleOrDefaultAsync(asset => asset.Id == id, cancellationToken);

    public async Task<Asset> CreateAsync(Asset asset, CancellationToken cancellationToken)
    {
        context.Assets.Add(asset);
        await SaveAsync(cancellationToken);
        return asset;
    }

    public async Task<Asset?> UpdateAsync(Guid id, string? inventoryNumber, string? name, AssetCategory category,
        AssetStatus status, Guid roomId, string? notes, CancellationToken cancellationToken)
    {
        var asset = await context.Assets.FindAsync([id], cancellationToken);
        if (asset is null)
        {
            return null;
        }

        asset.Update(inventoryNumber, name, category, status, roomId, notes);
        try
        {
            await SaveAsync(cancellationToken);
            return asset;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var asset = await context.Assets.FindAsync([id], cancellationToken);
        if (asset is null)
        {
            return false;
        }

        context.Assets.Remove(asset);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (SqliteConstraintErrors.IsUniqueViolation(exception))
        {
            throw new InventoryConflictException("Имущество с таким инвентарным номером уже существует.", exception);
        }
        catch (DbUpdateException exception) when (SqliteConstraintErrors.IsForeignKeyViolation(exception))
        {
            throw new DomainValidationException(nameof(Asset.RoomId), "Выбранная аудитория не найдена.");
        }
    }
}
