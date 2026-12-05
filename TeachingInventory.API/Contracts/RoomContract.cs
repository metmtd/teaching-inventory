using System.Text.Json.Serialization;
using TeachingInventory.Domain.Model;

namespace TeachingInventory.API.Contracts;

public sealed record RoomRequest(string? Code, string? Name, [property: JsonRequired] int Capacity);

public sealed record RoomResponse(Guid Id, string Code, string Name, int Capacity)
{
    public static RoomResponse FromModel(Room room) => new(room.Id, room.Code, room.Name, room.Capacity);
}
