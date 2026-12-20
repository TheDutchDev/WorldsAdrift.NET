using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Api;

/// <summary>The account behind the client's "Security" header. Endpoints that take this parameter require a login.</summary>
public sealed record BossaSession(AccountId Account)
{
    public static ValueTask<BossaSession> BindAsync(HttpContext context, ParameterInfo parameter)
    {
        ISessionStore sessions = context.RequestServices.GetRequiredService<ISessionStore>();
        AccountId account = sessions.Find(context.Request.Headers["Security"]) ?? throw new UnknownSessionException();
        return ValueTask.FromResult(new BossaSession(account));
    }
}
