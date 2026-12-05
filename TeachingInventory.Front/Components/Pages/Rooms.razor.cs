using Microsoft.AspNetCore.Components;
using TeachingInventory.Front.Services;

namespace TeachingInventory.Front.Components.Pages;

public partial class Rooms
{
    private RoomEntry[] rooms = [];
    private RoomForm? form;
    private RoomEntry? selectedRoom;
    private Guid? editingId;
    private string? notice;
    private string? error;
    private string search = "";
    private bool isLoading = true;
    private bool hasSnapshot;
    private bool isBusy;
    private bool confirmingDelete;
    private bool focusPanel;
    private ElementReference panelHeading;

    private IReadOnlyList<RoomEntry> VisibleRooms
    {
        get
        {
            var term = search.Trim();
            return term.Length == 0
                ? rooms
                : rooms.Where(room => room.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || room.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToArray();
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
            rooms = await Api.GetRoomsAsync();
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
        form = new RoomForm();
        focusPanel = true;
    }

    private async Task LoadRoomAsync(Guid id, bool edit)
    {
        if (isBusy) return;
        isBusy = true;
        ResetSelection();
        try
        {
            var room = await Api.GetRoomAsync(id);
            if (edit)
            {
                OpenEditor(room);
            }
            else
            {
                selectedRoom = room;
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

    private void OpenEditor(RoomEntry room)
    {
        ResetSelection();
        editingId = room.Id;
        form = RoomForm.From(room);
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
                await Api.UpdateRoomAsync(id, form);
                notice = "Аудитория обновлена.";
            }
            else
            {
                await Api.CreateRoomAsync(form);
                search = "";
                notice = "Аудитория добавлена.";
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
        if (isBusy || selectedRoom is not { } room) return;
        isBusy = true;
        error = null;
        try
        {
            await Api.DeleteRoomAsync(room.Id);
            notice = "Аудитория удалена.";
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
        selectedRoom = null;
        editingId = null;
        confirmingDelete = false;
    }
}
