namespace TeachingInventory.Infrastructure.Repository;

public sealed class InventoryConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException)
{
}
