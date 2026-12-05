using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TeachingInventory.Front.Services;

[JsonConverter(typeof(JsonStringEnumConverter<AssetCategory>))]
public enum AssetCategory
{
    Equipment,
    Furniture,
    Software
}

[JsonConverter(typeof(JsonStringEnumConverter<AssetStatus>))]
public enum AssetStatus
{
    InUse,
    Maintenance,
    Retired
}

public sealed record RoomEntry(Guid Id, string Code, string Name, int Capacity);

public sealed record AssetEntry(
    Guid Id,
    string InventoryNumber,
    string Name,
    AssetCategory Category,
    AssetStatus Status,
    Guid RoomId,
    string Notes);

public sealed class RoomForm
{
    [Required(ErrorMessage = "Введите код аудитории.")]
    [StringLength(24, ErrorMessage = "Код должен содержать не более 24 символов.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Введите название аудитории.")]
    [StringLength(120, ErrorMessage = "Название должно содержать не более 120 символов.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Введите количество мест.")]
    [Range(0, 1000, ErrorMessage = "Введите число мест от 0 до 1000.")]
    public int? Capacity { get; set; } = 0;

    public static RoomForm From(RoomEntry entry) => new()
    {
        Code = entry.Code,
        Name = entry.Name,
        Capacity = entry.Capacity
    };
}

public sealed class AssetForm
{
    [Required(ErrorMessage = "Введите инвентарный номер.")]
    [StringLength(40, ErrorMessage = "Номер должен содержать не более 40 символов.")]
    public string InventoryNumber { get; set; } = "";

    [Required(ErrorMessage = "Введите название имущества.")]
    [StringLength(120, ErrorMessage = "Название должно содержать не более 120 символов.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Выберите категорию.")]
    public AssetCategory? Category { get; set; }

    [Required(ErrorMessage = "Выберите статус.")]
    public AssetStatus? Status { get; set; } = AssetStatus.InUse;

    [Required(ErrorMessage = "Выберите аудиторию.")]
    public Guid? RoomId { get; set; }

    [StringLength(500, ErrorMessage = "Примечание должно содержать не более 500 символов.")]
    public string Notes { get; set; } = "";

    public static AssetForm From(AssetEntry entry) => new()
    {
        InventoryNumber = entry.InventoryNumber,
        Name = entry.Name,
        Category = entry.Category,
        Status = entry.Status,
        RoomId = entry.RoomId,
        Notes = entry.Notes
    };
}

public static class AssetLabels
{
    public static string Category(AssetCategory category) => category switch
    {
        AssetCategory.Equipment => "Оборудование",
        AssetCategory.Furniture => "Мебель",
        AssetCategory.Software => "Программное обеспечение",
        _ => category.ToString()
    };

    public static string Status(AssetStatus status) => status switch
    {
        AssetStatus.InUse => "В эксплуатации",
        AssetStatus.Maintenance => "На обслуживании",
        AssetStatus.Retired => "Списано",
        _ => status.ToString()
    };
}
