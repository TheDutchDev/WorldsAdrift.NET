namespace WorldsAdrift.Domain.Social;

public sealed record Rank(string Uid, RankKind Kind, string Name, RankPermissions Permissions)
{
    public bool IsEditable => Kind == RankKind.Custom;

    public bool Allows(RankPermissions permission) => (Permissions & permission) != 0;
}
