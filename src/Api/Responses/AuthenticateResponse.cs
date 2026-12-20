namespace WorldsAdrift.Api.Responses;

/// <param name="ScreenName">Empty tells the client that the account still has to name its main character.</param>
public sealed record AuthenticateResponse(bool Success, string Token, string PlayerId, string BossaId, string ScreenName);
