using Microsoft.AspNetCore.Components;
using TeachingInventory.Front.Services;

namespace TeachingInventory.Front.Components.Pages;

public partial class Assets
{
    private static readonly AssetCategory[] AllCategories = Enum.GetValues<AssetCategory>();
    private static readonly AssetStatus[] AllStatuses = Enum.GetValues<AssetStatus>();

    private AssetEntry[] assets = [];
    private RoomEntry[] rooms = [];
    private Dictionary<Guid, RoomEntry> roomsById = [];
    private AssetForm? form;
    private AssetEntry? selectedAsset;
    private Guid? editingId;
    private string? notice;
    private string? error;
    private string search = "";
    private AssetCategory? categoryFilter;
    private bool isLoading = true;
    private bool hasSnapshot;
    private bool isBusy;
    private bool confirmingDelete;
    private bool focusPanel;
    private ElementReference panelHeading;

    private IReadOnlyList<AssetEntry> VisibleAssets
    {
        get
        {
            var term = search.Trim();
            return assets.Where(asset =>
                (categoryFilter is null || asset.Category == categoryFilter) &&
                (term.Length == 0 ||
                 asset.InventoryNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                 asset.Name.Contains(term, StringComparison.OrdinalIgnoreCase))).ToArray();
        }
    }

    protected override Task OnInitializedAsync() => ReloadAsync();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (focusPanel)
        {
            focusPanel = false;
            await panelHeading.FocusAsync();
        }
    }

    private async Task ReloadAsync()
    {
        error = null;
        try
        {
            var loadAssets = Api.GetAssetsAsync();
            var loadRooms = Api.GetRoomsAsync();
            await Task.WhenAll(loadAssets, loadRooms);
            rooms = await loadRooms;
            assets = await loadAssets;
            roomsById = rooms.ToDictionary(room => room.Id);
            hasSnapshot = true;
        }
        catch (InventoryApiException problem)
        {
            error = problem.Message;
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task RefreshAsync()
    {
        if (isBusy) return;
        isBusy = true;
        notice = null;
        try
        {
            await ReloadAsync();
        }
        finally
        {
            isBusy = false;
        }
    }

    private void OpenNew()
    {
        ResetSelection();
        form = new AssetForm();
        focusPanel = true;
    }

    private async Task LoadAssetAsync(Guid id, bool edit)
    {
        if (isBusy) return;
        isBusy = true;
        ResetSelection();
        try
        {
            var asset = await Api.GetAssetAsync(id);
            if (edit)
            {
                OpenEditor(asset);
            }
            else
            {
                selectedAsset = asset;
                focusPanel = true;
            }
        }
        catch (InventoryApiException problem)
        {
            error = problem.Message;
        }
        finally
        {
            isBusy = false;
        }
    }

    private void OpenEditor(AssetEntry asset)
    {
        ResetSelection();
        editingId = asset.Id;
        form = AssetForm.From(asset);
        focusPanel = true;
    }

    private async Task SaveAsync()
    {
        if (isBusy || form is null) return;
        isBusy = true;
        error = null;
        try
        {
            if (editingId is Guid id)
            {
                await Api.UpdateAssetAsync(id, form);
                notice = "Запись об имуществе обновлена.";
            }
            else
            {
                await Api.CreateAssetAsync(form);
                search = "";
                categoryFilter = null;
                notice = "Имущество добавлено.";
            }
            ClearPanel();
            focusPanel = true;
            await ReloadAsync();
        }
        catch (InventoryApiException problem)
        {
            error = problem.Message;
        }
        finally
        {
            isBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (isBusy || selectedAsset is not { } asset) return;
        isBusy = true;
        error = null;
        try
        {
            await Api.DeleteAssetAsync(asset.Id);
            notice = "Запись об имуществе удалена.";
            ClearPanel();
            focusPanel = true;
            await ReloadAsync();
        }
        catch (InventoryApiException problem)
        {
            error = problem.Message;
        }
        finally
        {
            isBusy = false;
        }
    }

    private static string RoomLabel(RoomEntry room) => $"{room.Code} — {room.Name}";

    private string GetRoomCode(Guid id) =>
        roomsById.TryGetValue(id, out var room) ? room.Code : "—";

    private string GetRoomName(Guid id) =>
        roomsById.TryGetValue(id, out var room) ? RoomLabel(room) : "Аудитория отсутствует в списке";

    private void RequestDelete()
    {
        confirmingDelete = true;
        focusPanel = true;
    }

    private void CancelDelete()
    {
        confirmingDelete = false;
        error = null;
        focusPanel = true;
    }

    private void ClosePanel()
    {
        ResetSelection();
        focusPanel = true;
    }

    private void ResetSelection()
    {
        ClearPanel();
        error = null;
        notice = null;
    }

    private void ClearPanel()
    {
        form = null;
        selectedAsset = null;
        editingId = null;
        confirmingDelete = false;
    }
}
