using Microsoft.AspNetCore.Mvc;
using TeachingInventory.API.Contracts;
using TeachingInventory.Domain.Model;
using TeachingInventory.Infrastructure.Repository;

namespace TeachingInventory.API.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(RoomRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RoomResponse[]>> List(CancellationToken cancellationToken)
    {
        var rooms = await repository.ListAsync(cancellationToken);
        return rooms.Select(RoomResponse.FromModel).ToArray();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var room = await repository.GetAsync(id, cancellationToken);
        if (room is null)
        {
            return RoomNotFound();
        }

        return RoomResponse.FromModel(room);
    }

    [HttpPost]
    public async Task<ActionResult<RoomResponse>> Create(RoomRequest request, CancellationToken cancellationToken)
    {
        var room = new Room(request.Code, request.Name, request.Capacity);
        await repository.CreateAsync(room, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = room.Id }, RoomResponse.FromModel(room));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RoomResponse>> Update(Guid id, RoomRequest request, CancellationToken cancellationToken)
    {
        var room = await repository.UpdateAsync(id, request.Code, request.Name, request.Capacity, cancellationToken);
        if (room is null)
        {
            return RoomNotFound();
        }

        return RoomResponse.FromModel(room);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            return RoomNotFound();
        }

        return NoContent();
    }

    private ObjectResult RoomNotFound() =>
        Problem(statusCode: StatusCodes.Status404NotFound, detail: "Аудитория не найдена.");
}
