namespace WorldsAdrift.Domain.World;

/// <summary>The components of a player that have a special role between server and client.</summary>
public static class PlayerComponents
{
    /// <summary>ReferenceDataState: carries the answer to a reference data request.</summary>
    public static ComponentId ReferenceData { get; } = new(1097);

    /// <summary>ReferenceDataRequestState: the client asks for item and schematic descriptions through it.</summary>
    public static ComponentId ReferenceDataRequest { get; } = new(6908);

    /// <summary>DevelopmentConsoleState: carries the server's heartbeat.</summary>
    public static ComponentId Heartbeat { get; } = new(1006);

    /// <summary>InventoryModificationState: the client asks for changes to the inventory through it.</summary>
    public static ComponentId InventoryRequest { get; } = new(1082);

    /// <summary>PlayerCraftingInteractionState: the client uses the workbench through it.</summary>
    public static ComponentId CraftingRequest { get; } = new(1003);

    /// <summary>InteractAgentState: the client tells what the player selects, looks at and uses.</summary>
    public static ComponentId Interaction { get; } = new(1211);

    /// <summary>MultitoolSalvagerState: what the player hits with the salvage tool.</summary>
    public static ComponentId Salvager { get; } = new(2106);

    /// <summary>TreeCutterState: which part of a tree the salvage tool points at.</summary>
    public static ComponentId TreeAim { get; } = new(1037);

    /// <summary>LogoutState: the client asks to leave the world through it.</summary>
    public static ComponentId LogoutRequest { get; } = new(1145);

    /// <summary>EngineLatency: the client measures its connection to the game logic with it.</summary>
    public static ComponentId LogicPing { get; } = new(190302);

    /// <summary>ClientPhysicsLatency: the client measures its connection to the physics with it.</summary>
    public static ComponentId PhysicsPing { get; } = new(190300);
}
