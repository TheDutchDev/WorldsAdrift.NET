using System.Collections.Concurrent;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.Accounts;

public sealed class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<string, AccountId> _accounts = new();

    public string Open(AccountId account)
    {
        string token = Guid.NewGuid().ToString("N");
        _accounts[token] = account;
        return token;
    }

    public AccountId? Find(string? token) =>
        token is not null && _accounts.TryGetValue(token, out AccountId account) ? account : null;
}
