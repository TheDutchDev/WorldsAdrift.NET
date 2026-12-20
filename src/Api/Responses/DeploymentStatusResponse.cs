namespace WorldsAdrift.Api.Responses;

/// <param name="Status">"up", "down" or "maintenance".</param>
/// <param name="Population">"low", "medium" or "high".</param>
public sealed record DeploymentStatusResponse(string Name, string Server, string Status, string Population);
