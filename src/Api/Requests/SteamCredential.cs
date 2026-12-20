namespace WorldsAdrift.Api.Requests;

/// <summary>The Steam ticket in "secret" is not read: this server trusts the local client.</summary>
public sealed record SteamCredential(string UserKey);
