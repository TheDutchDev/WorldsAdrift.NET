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

    /// <summary>PistolState: whether the player fires.</summary>
    public static ComponentId Firing { get; } = new(1096);

    /// <summary>ShotValidationRequestState: what the player's bullets hit.</summary>
    public static ComponentId BulletImpact { get; } = new(1247);

    /// <summary>TurretControlInput: where the player behind a gun looks, and when that player fires.</summary>
    public static ComponentId Aiming { get; } = new(1112);

    /// <summary>MountedGunShotState: what the pellets of the player's swivel gun hit.</summary>
    public static ComponentId Pellets { get; } = new(4444);

    /// <summary>TreeCutterState: which part of a tree the salvage tool points at.</summary>
    public static ComponentId TreeAim { get; } = new(1037);

    /// <summary>ScannerToolPlayerState: what the player scans.</summary>
    public static ComponentId Scanner { get; } = new(2107);

    /// <summary>ItemPlacingState: where the player puts an item down.</summary>
    public static ComponentId Placing { get; } = new(1017);

    /// <summary>KnowledgeClientState: what the player buys in the knowledge tree.</summary>
    public static ComponentId Spending { get; } = new(1334);

    /// <summary>SchematicsUnlearnerState: which schematics the player forgets.</summary>
    public static ComponentId Forgetting { get; } = new(1260);

    /// <summary>ShipHullAgentClientState: which hulls the player loads, draws and saves.</summary>
    public static ComponentId HullRequest { get; } = new(1208);

    /// <summary>PlayerShipBlueprintInteractionState: what the player does with the blueprints of whole ships.</summary>
    public static ComponentId BlueprintRequest { get; } = new(1270);

    /// <summary>EntityLoadingResponse: whether the client has put the player together.</summary>
    public static ComponentId LoadingResponse { get; } = new(190001);

    /// <summary>LorePiecesCollectorClientState: the client asks for the texts of old writings through it.</summary>
    public static ComponentId LoreRequest { get; } = new(1241);

    /// <summary>PlacementToolPlayerState: which ship part the player begins to move.</summary>
    public static ComponentId Lifting { get; } = new(1239);

    /// <summary>BuilderState: where the player puts a ship part.</summary>
    public static ComponentId Building { get; } = new(1070);

    /// <summary>ShipControlInput: how the player moves the levers of the helm.</summary>
    public static ComponentId Steering { get; } = new(1111);

    /// <summary>TransformState: where the player is.</summary>
    public static ComponentId Movement { get; } = new(190602);

    /// <summary>RopeControlPoints: where the rope of the player's grappling hook runs.</summary>
    public static ComponentId Rope { get; } = new(1098);

    /// <summary>PlayerPushingState: what the player walks into.</summary>
    public static ComponentId Shoving { get; } = new(1141);

    /// <summary>UtilitySlotActivatedState: which of the worn gear is turned on.</summary>
    public static ComponentId Gear { get; } = new(6910);

    /// <summary>ImpactState: how hard the player falls or is hit.</summary>
    public static ComponentId Impact { get; } = new(1078);

    /// <summary>RespawnClientState: where a dead player wants to come back.</summary>
    public static ComponentId Revival { get; } = new(1093);

    /// <summary>PlayerQuestState: how far the player is with the tutorial and other quests.</summary>
    public static ComponentId Quests { get; } = new(8053);

    /// <summary>PlayerPropertiesClientState: what the client wants to remember about the player.</summary>
    public static ComponentId Notes { get; } = new(6909);

    /// <summary>LogoutState: the client asks to leave the world through it.</summary>
    public static ComponentId LogoutRequest { get; } = new(1145);

    /// <summary>EngineLatency: the client measures its connection to the game logic with it.</summary>
    public static ComponentId LogicPing { get; } = new(190302);

    /// <summary>ClientPhysicsLatency: the client measures its connection to the physics with it.</summary>
    public static ComponentId PhysicsPing { get; } = new(190300);
}
