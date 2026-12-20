using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace WorldsAdrift.Api.Responses;

/// <summary>A JSON reply that states its length. The game's SpatialOS library cannot read chunked replies, which are ASP.NET's default.</summary>
public sealed class UnchunkedJson<TValue>(TValue value, int statusCode = StatusCodes.Status200OK) : IResult
{
    public async Task ExecuteAsync(HttpContext httpContext)
    {
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(value, JsonSerializerOptions.Web);
        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";
        httpContext.Response.ContentLength = body.Length;
        await httpContext.Response.Body.WriteAsync(body, httpContext.RequestAborted);
    }
}
