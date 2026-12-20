using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class RecordingGateway : IClientGateway
{
    public List<string> Sent { get; } = [];

    public void LoadPrefab(ClientId client, Prefab prefab) => Sent.Add($"load {Describe(prefab)}");

    public void AddEntity(ClientId client, EntitySnapshot snapshot) => Sent.Add(
        $"entity {snapshot.Entity.Value} {Describe(snapshot.Prefab)}, components {Join(snapshot.Components.Select(component => component.Id))}, authority {Join(snapshot.Authority)}");

    public void RemoveEntity(ClientId client, EntityId entity) => Sent.Add($"remove {entity.Value}");

    public void UpdateComponent(ClientId client, EntityId entity, ComponentPayload update) =>
        Sent.Add($"update {entity.Value}: {update.Id.Value}");

    public void SendCommand(ClientId client, EntityId target, ComponentPayload command) => Sent.Add($"command {target.Value}: {command.Id.Value}");

    public void AnswerCommand(ClientId client, uint request, ComponentPayload answer) => Sent.Add($"answer {request}: {answer.Id.Value}");

    private static string Describe(Prefab prefab) => prefab.Context == Prefab.DefaultContext ? prefab.Name : $"{prefab.Name}@{prefab.Context}";

    private static string Join(IEnumerable<ComponentId> components) => string.Join(',', components.Select(component => component.Value));
}
