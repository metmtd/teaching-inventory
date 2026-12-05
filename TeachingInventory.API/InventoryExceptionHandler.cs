using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using TeachingInventory.Domain.Model;
using TeachingInventory.Infrastructure.Repository;

namespace TeachingInventory.API;

public sealed class InventoryExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        IResult? response = exception switch
        {
            DomainValidationException validation => Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    [JsonNamingPolicy.CamelCase.ConvertName(validation.PropertyName)] = [validation.Message]
                },
                title: "Проверьте данные."),
            InventoryConflictException conflict => Results.Problem(
                detail: conflict.Message,
                statusCode: StatusCodes.Status409Conflict,
                title: "Операция конфликтует с данными реестра."),
            _ => null
        };

        if (response is null)
        {
            return false;
        }

        await response.ExecuteAsync(httpContext);
        return true;
    }
}
