namespace TeachingInventory.Domain.Model;

public sealed class Asset
{
    public const int InventoryNumberMaxLength = 40;
    public const int NameMaxLength = 120;
    public const int NotesMaxLength = 500;

    private Asset() { }

    public Asset(string? inventoryNumber, string? name, AssetCategory category, AssetStatus status,
        Guid roomId, string? notes)
    {
        Id = Guid.NewGuid();
        Update(inventoryNumber, name, category, status, roomId, notes);
    }

    public Guid Id { get; private set; }
    public string InventoryNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public AssetCategory Category { get; private set; }
    public AssetStatus Status { get; private set; }
    public Guid RoomId { get; private set; }
    public Room Room { get; private set; } = null!;
    public string Notes { get; private set; } = string.Empty;

    public void Update(string? inventoryNumber, string? name, AssetCategory category, AssetStatus status,
        Guid roomId, string? notes)
    {
        var normalizedNumber = inventoryNumber?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(normalizedNumber) || normalizedNumber.Length > InventoryNumberMaxLength)
        {
            throw new DomainValidationException(nameof(InventoryNumber),
                $"Инвентарный номер должен содержать от 1 до {InventoryNumberMaxLength} символов.");
        }

        var normalizedName = name?.Trim();
        if (string.IsNullOrEmpty(normalizedName) || normalizedName.Length > NameMaxLength)
        {
            throw new DomainValidationException(nameof(Name), $"Название должно содержать от 1 до {NameMaxLength} символов.");
        }

        if (!Enum.IsDefined(category))
        {
            throw new DomainValidationException(nameof(Category), "Выберите категорию имущества.");
        }

        if (!Enum.IsDefined(status))
        {
            throw new DomainValidationException(nameof(Status), "Выберите состояние имущества.");
        }

        if (roomId == Guid.Empty)
        {
            throw new DomainValidationException(nameof(RoomId), "Выберите аудиторию.");
        }

        var normalizedNotes = notes?.Trim() ?? string.Empty;
        if (normalizedNotes.Length > NotesMaxLength)
        {
            throw new DomainValidationException(nameof(Notes), $"Примечание должно содержать не более {NotesMaxLength} символов.");
        }

        InventoryNumber = normalizedNumber;
        Name = normalizedName;
        Category = category;
        Status = status;
        RoomId = roomId;
        Notes = normalizedNotes;
    }
}
