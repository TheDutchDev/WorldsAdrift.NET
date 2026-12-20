using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.Accounts;

public interface ISessionStore
{
    string Open(AccountId account);

    AccountId? Find(string? token);
}
