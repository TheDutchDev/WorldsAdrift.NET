using System.Diagnostics;
using Bossa.Travellers.Player;
using Improbable;
using Improbable.Worker;
using Newtonsoft.Json;

namespace WorldsAdrift.EndToEnd;

/// <summary>
/// Connects the way the game does, with the game's own unmodified SpatialOS libraries.
/// Like the game, it acknowledges prefabs and then asks for the components it wants.
/// </summary>
public sealed class WorldClient : IDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly Connection _connection;
    private readonly View _view;

    /// <summary>Whether only a part of something that belongs together has arrived. The game waits for the rest too.</summary>
    private bool _isIncomplete;

    /// <param name="lobby">The address the game gets as Improbable.Ip and Improbable.Port.</param>
    /// <param name="sessionToken">The token the game received from the lobby.</param>
    /// <param name="characterUid">The character the player picked.</param>
    /// <param name="streamCount">The game's default is 32.</param>
    public WorldClient(Uri lobby, string sessionToken, string characterUid, byte streamCount = 1)
        : this(lobby, "UnityClient", streamCount, new Dictionary<string, string>
        {
            ["platform"] = "steam",
            ["bossaNetGameClientToken"] = sessionToken,
            ["characterUid"] = characterUid,
        })
    {
    }

    private WorldClient(Uri lobby, string workerType, byte streamCount, Dictionary<string, string> metadata)
    {
        // The SDK only finds components in assemblies that are already loaded.
        _ = new PlayerName.Data(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        _view = new View();
        _view.OnAssetLoad(prefab =>
        {
            LoadedPrefabs.Add(prefab.Name);
            _connection!.SendAssetLoadedResponse(prefab.AssetType, prefab.Name, prefab.Context);
        });
        _view.OnCriticalSection(section => _isIncomplete = section.InCriticalSection);
        _view.OnRemoveEntity(entity => Prefabs.Remove(entity.EntityId));
        _view.OnAddEntity(entity => Prefabs[entity.EntityId] = entity.PrefabName);

        ConnectionParameters parameters = Parameters(workerType, streamCount, metadata);
        using Future<Connection> connecting = Connection.ConnectAsync(lobby.Host, (ushort)lobby.Port, parameters);
        _connection = connecting.Get((uint)Patience.TotalMilliseconds) is { HasValue: true } connected
            ? connected.Value
            : throw new TimeoutException("The server did not let the client in.");
    }

    public bool IsConnected => _connection.IsConnected;

    /// <summary>A setting that the server decides, or null when it leaves it to the game.</summary>
    public string? Setting(string name) => _connection.GetWorkerFlag(name) is { HasValue: true } setting ? setting.Value : null;

    public List<string> LoadedPrefabs { get; } = [];

    public Dictionary<EntityId, string> Prefabs { get; } = [];

    public EntityId WaitForEntity(string prefab)
    {
        WaitUntil(() => Prefabs.ContainsValue(prefab), $"entity '{prefab}'");
        return Prefabs.First(entity => entity.Value == prefab).Key;
    }

    public void Want(EntityId entity, IEnumerable<uint> components) => _connection.SendComponentInterest(
        entity, components.ToDictionary(component => component, _ => new InterestOverride { IsInterested = true }));

    public IComponentData<TComponent> WaitForComponent<TComponent>(EntityId entity) where TComponent : IComponentMetaclass
    {
        WaitUntil(() => Find(entity)?.Contains<TComponent>() ?? false, typeof(TComponent).Name);
        return Find(entity)!.Get<TComponent>().Value;
    }

    public void WaitForAuthority<TComponent>(EntityId entity) where TComponent : IComponentMetaclass =>
        WaitUntil(() => HasAuthority<TComponent>(entity), $"authority over {typeof(TComponent).Name}");

    public bool HasAuthority<TComponent>(EntityId entity) where TComponent : IComponentMetaclass =>
        Find(entity)?.HasAuthority<TComponent>() ?? false;

    public IReadOnlySet<uint> ComponentsOf(EntityId entity) => Find(entity)?.GetComponents().ToHashSet() ?? [];

    public void OnUpdate<TComponent>(Action<IComponentUpdate<TComponent>> handle) where TComponent : IComponentMetaclass =>
        _view.OnComponentUpdate<TComponent>(update => handle(update.Update));

    public void Send<TComponent>(EntityId entity, IComponentUpdate<TComponent> update, bool legacyCallbacks = true)
        where TComponent : IComponentMetaclass => _connection.SendComponentUpdate(entity, update, legacyCallbacks);

    public void Command<TCommand>(EntityId target, ICommandRequest<TCommand> command) where TCommand : ICommandMetaclass, new() =>
        _connection.SendCommandRequest(target, command, (uint)Patience.TotalMilliseconds);

    public void OnAnswer<TCommand>(Action handle) where TCommand : ICommandMetaclass, new() =>
        _view.OnCommandResponse<TCommand>(answer => Assert.Equal(StatusCode.Success, Answered(answer.StatusCode, handle)));

    public void OnCommand<TCommand>(Action<ICommandRequest<TCommand>> handle) where TCommand : ICommandMetaclass, new() =>
        _view.OnCommandRequest<TCommand>(command => handle(command.Request));

    public void WaitUntil(Func<bool> condition, string what)
    {
        Stopwatch waited = Stopwatch.StartNew();
        while (_isIncomplete || !condition())
        {
            Assert.True(waited.Elapsed < Patience, $"Timed out waiting for {what}.");
            ProcessEvents();
        }
    }

    public void ProcessFor(TimeSpan duration)
    {
        Stopwatch elapsed = Stopwatch.StartNew();
        while (elapsed.Elapsed < duration)
        {
            ProcessEvents();
        }
    }

    public void Dispose()
    {
        _view.Dispose();
        _connection.Dispose();
    }

    private static StatusCode Answered(StatusCode status, Action handle)
    {
        handle();
        return status;
    }

    private static ConnectionParameters Parameters(string workerType, byte streamCount, Dictionary<string, string> metadata) => new()
    {
        WorkerType = workerType,
        WorkerId = $"{workerType}{Guid.NewGuid()}",
        Metadata = JsonConvert.SerializeObject(metadata),
        EnableAssetLoadRequestCallbacks = true,
        Network =
        {
            ConnectionType = NetworkConnectionType.Tcp,
            UseExternalIp = true,
            Tcp = { MultiplexLevel = streamCount },
        },
    };

    private Entity? Find(EntityId entity) => _view.Entities.TryGetValue(entity, out Entity? found) ? found : null;

    private void ProcessEvents()
    {
        using (OpList operations = _connection.GetOpList(0))
        {
            _view.Process(operations);
        }

        Thread.Sleep(1);
    }
}
