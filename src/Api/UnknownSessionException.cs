namespace WorldsAdrift.Api;

public sealed class UnknownSessionException() : Exception("Your session has expired. Please restart the game.");
