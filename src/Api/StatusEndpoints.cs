using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using WorldsAdrift.Api.Responses;

namespace WorldsAdrift.Api;

public static class StatusEndpoints
{
    public static IEndpointRouteBuilder MapStatus(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/deploymentStatus", Deployments);
        routes.MapGet("/checkVersion/{build}", (string build) => new VersionCheckResponse(VersionCheck: true));
        routes.MapGet("/clientReleaseNotes/{build}", (string build) => ReleaseNotes.Text);
        return routes;
    }

    private static Dictionary<string, DeploymentStatusResponse> Deployments(DeploymentOptions deployment) => new()
    {
        [deployment.Identifier] = new DeploymentStatusResponse(deployment.Name, deployment.Identifier, "up", "low"),
    };
}
