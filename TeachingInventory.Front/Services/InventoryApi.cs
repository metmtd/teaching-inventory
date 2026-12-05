using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace TeachingInventory.Front.Services;

public sealed class InventoryApi(HttpClient client)
{
    public Task<RoomEntry[]> GetRoomsAsync() => ReadAsync<RoomEntry[]>("api/rooms");
    public Task<RoomEntry> GetRoomAsync(Guid id) => ReadAsync<RoomEntry>($"api/rooms/{id}");
    public Task CreateRoomAsync(RoomForm form) => WriteAsync(HttpMethod.Post, "api/rooms", form);
    public Task UpdateRoomAsync(Guid id, RoomForm form) => WriteAsync(HttpMethod.Put, $"api/rooms/{id}", form);
    public Task DeleteRoomAsync(Guid id) => WriteAsync(HttpMethod.Delete, $"api/rooms/{id}");

    public Task<AssetEntry[]> GetAssetsAsync() => ReadAsync<AssetEntry[]>("api/assets");
    public Task<AssetEntry> GetAssetAsync(Guid id) => ReadAsync<AssetEntry>($"api/assets/{id}");
    public Task CreateAssetAsync(AssetForm form) => WriteAsync(HttpMethod.Post, "api/assets", form);
    public Task UpdateAssetAsync(Guid id, AssetForm form) => WriteAsync(HttpMethod.Put, $"api/assets/{id}", form);
    public Task DeleteAssetAsync(Guid id) => WriteAsync(HttpMethod.Delete, $"api/assets/{id}");

    private async Task<T> ReadAsync<T>(string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        using var response = await SendAsync(request);
        try
        {
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new InventoryApiException("API вернул пустой ответ.");
        }
        catch (JsonException)
        {
            throw new InventoryApiException("API вернул данные в неожиданном формате.");
        }
        catch (NotSupportedException)
        {
            throw new InventoryApiException("API вернул данные в неожиданном формате.");
        }
    }

    private async Task WriteAsync(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType());
        }
        using var response = await SendAsync(request);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
    {
        HttpResponseMessage response;
        try
        {
            response = await client.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new InventoryApiException("Нет связи с API. Проверьте запуск API и повторите действие.");
        }
        catch (OperationCanceledException)
        {
            throw new InventoryApiException("API не ответил вовремя. Повторите действие.");
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        using (response)
        {
            var message = await ReadProblemAsync(response);
            throw new InventoryApiException(message, response.StatusCode);
        }
    }

    private static async Task<string> ReadProblemAsync(HttpResponseMessage response)
    {
        if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
                if (problem?.Errors.Values.SelectMany(errors => errors).ToArray() is { Length: > 0 } messages)
                {
                    return string.Join(" ", messages);
                }

                if (!string.IsNullOrWhiteSpace(problem?.Detail))
                {
                    return problem.Detail;
                }
            }
            catch (JsonException)
            {
                // Fall back to the HTTP status when the server's error body cannot be read.
            }
        }

        return response.StatusCode switch
        {
            HttpStatusCode.BadRequest => "Проверьте значения полей формы.",
            HttpStatusCode.NotFound => "Запись не найдена. Возможно, список был изменён.",
            HttpStatusCode.Conflict => "Действие конфликтует с существующей записью.",
            _ => $"API вернул ошибку ({(int)response.StatusCode}). Повторите действие."
        };
    }
}

public sealed class InventoryApiException(string message, HttpStatusCode? statusCode = null) : Exception(message)
{
    public HttpStatusCode? StatusCode { get; } = statusCode;
}
