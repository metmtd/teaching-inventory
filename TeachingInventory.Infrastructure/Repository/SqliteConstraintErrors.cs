using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace TeachingInventory.Infrastructure.Repository;

internal static class SqliteConstraintErrors
{
    private const int UniqueConstraint = 2067;
    private const int ForeignKeyConstraint = 787;
    private const int TriggerConstraint = 1811;

    public static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: UniqueConstraint };

    public static bool IsForeignKeyViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: ForeignKeyConstraint or TriggerConstraint };
}
