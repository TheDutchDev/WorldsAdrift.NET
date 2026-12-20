using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using WorldsAdrift.Api.Responses;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

/// <summary>Turns a refused request into the status code and "desc" message the client shows.</summary>
public sealed class RefusalHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (StatusFor(exception) is not { } status)
        {
            return false;
        }

        await new UnchunkedJson<Refusal>(new Refusal(exception.Message), status).ExecuteAsync(context);
        return true;
    }

    private static int? StatusFor(Exception exception) => exception switch
    {
        UnknownSessionException => StatusCodes.Status401Unauthorized,
        CharacterNotFoundException => StatusCodes.Status404NotFound,
        NoFreeCharacterSlotException => StatusCodes.Status400BadRequest,
        InvalidCharacterNameException => StatusCodes.Status400BadRequest,
        CharacterNameTakenException => StatusCodes.Status409Conflict,
        _ => null,
    };
}
