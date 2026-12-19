using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Middleware;

// База данных остаётся последней проверкой при одновременных запросах.
public class DatabaseConflictHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DbUpdateException { InnerException: SqliteException error })
            return false;

        var message = error.SqliteExtendedErrorCode switch
        {
            2067 => "Категория с таким названием уже существует.",
            787 or 1811 => "Операция нарушает связь рецепта с автором или категорией.",
            _ => null
        };
        if (message is null)
            return false;

        await Results.Problem(statusCode: 409, title: "Конфликт данных", detail: message)
            .ExecuteAsync(context);
        return true;
    }
}
