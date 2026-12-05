using Microsoft.AspNetCore.Mvc;
using TeachingInventory.API.Contracts;
using TeachingInventory.Domain.Model;
using TeachingInventory.Infrastructure.Repository;

namespace TeachingInventory.API.Controllers;

[ApiController]
[Route("api/assets")]
public sealed class AssetsController(AssetRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<AssetResponse[]>> List(CancellationToken cancellationToken)
    {
        var assets = await repository.ListAsync(cancellationToken);
        return assets.Select(AssetResponse.FromModel).ToArray();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssetResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var asset = await repository.GetAsync(id, cancellationToken);
        if (asset is null)
        {
            return AssetNotFound();
        }

        return AssetResponse.FromModel(asset);
    }

    [HttpPost]
    public async Task<ActionResult<AssetResponse>> Create(AssetRequest request, CancellationToken cancellationToken)
    {
        var asset = new Asset(request.InventoryNumber, request.Name, request.Category, request.Status,
            request.RoomId, request.Notes);
        await repository.CreateAsync(asset, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = asset.Id }, AssetResponse.FromModel(asset));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AssetResponse>> Update(Guid id, AssetRequest request, CancellationToken cancellationToken)
    {
        var asset = await repository.UpdateAsync(id, request.InventoryNumber, request.Name, request.Category,
            request.Status, request.RoomId, request.Notes, cancellationToken);
        if (asset is null)
        {
            return AssetNotFound();
        }

        return AssetResponse.FromModel(asset);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            return AssetNotFound();
        }

        return NoContent();
    }

    private ObjectResult AssetNotFound() =>
        Problem(statusCode: StatusCodes.Status404NotFound, detail: "Имущество не найдено.");
}
