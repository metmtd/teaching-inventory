using Microsoft.EntityFrameworkCore;
using TeachingInventory.Domain.Model;
using TeachingInventory.Infrastructure.Data;

namespace TeachingInventory.Infrastructure.Repository;

public sealed class RoomRepository(InventoryDbContext context)
{
    public Task<List<Room>> ListAsync(CancellationToken cancellationToken) =>
        context.Rooms.AsNoTracking().OrderBy(room => room.Code).ToListAsync(cancellationToken);

    public Task<Room?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        context.Rooms.AsNoTracking().SingleOrDefaultAsync(room => room.Id == id, cancellationToken);

    public async Task<Room> CreateAsync(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Add(room);
        await SaveAsync(cancellationToken);
        return room;
    }

    public async Task<Room?> UpdateAsync(Guid id, string? code, string? name, int capacity,
        CancellationToken cancellationToken)
    {
        var room = await context.Rooms.FindAsync([id], cancellationToken);
        if (room is null)
        {
            return null;
        }

        room.Update(code, name, capacity);
        try
        {
            await SaveAsync(cancellationToken);
            return room;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await context.Rooms.FindAsync([id], cancellationToken);
        if (room is null)
        {
            return false;
        }

        context.Rooms.Remove(room);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        catch (DbUpdateException exception) when (SqliteConstraintErrors.IsForeignKeyViolation(exception))
        {
            throw new InventoryConflictException(
                "Удаление невозможно, пока за аудиторией числится имущество.", exception);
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
            throw new InventoryConflictException("Аудитория с таким кодом уже существует.", exception);
        }
    }
}
