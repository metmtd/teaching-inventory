namespace TeachingInventory.Domain.Model;

public sealed class Room
{
    public const int CodeMaxLength = 24;
    public const int NameMaxLength = 120;
    public const int MaxCapacity = 1_000;

    private readonly List<Asset> _assets = [];

    private Room() { }

    public Room(string? code, string? name, int capacity)
    {
        Id = Guid.NewGuid();
        Update(code, name, capacity);
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public IReadOnlyCollection<Asset> Assets => _assets.AsReadOnly();

    public void Update(string? code, string? name, int capacity)
    {
        var normalizedCode = code?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(normalizedCode) || normalizedCode.Length > CodeMaxLength)
        {
            throw new DomainValidationException(nameof(Code), $"Код аудитории должен содержать от 1 до {CodeMaxLength} символов.");
        }

        var normalizedName = name?.Trim();
        if (string.IsNullOrEmpty(normalizedName) || normalizedName.Length > NameMaxLength)
        {
            throw new DomainValidationException(nameof(Name), $"Название должно содержать от 1 до {NameMaxLength} символов.");
        }

        if (capacity is < 0 or > MaxCapacity)
        {
            throw new DomainValidationException(nameof(Capacity), $"Вместимость должна быть от 0 до {MaxCapacity} мест.");
        }

        Code = normalizedCode;
        Name = normalizedName;
        Capacity = capacity;
    }
}
