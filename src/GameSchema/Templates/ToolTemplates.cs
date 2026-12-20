using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Motion;
using Bossa.Travellers.Player;
using Bossa.Travellers.Salvaging;
using Bossa.Travellers.Scanning;
using Bossa.Travellers.Shooting;
using Bossa.Travellers.Utilityslot;
using Improbable.Collections;
using Improbable.Corelib.Math;
using Improbable.Math;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The gauntlet's tools, weapons, instruments, and everything else a player does with hands.</summary>
internal sealed class ToolTemplates : IComponentTemplates
{
    private const int SalvagerDamage = 10;
    private const float SalvagerReachInMetres = 15;
    private const float PistolRangeInMetres = 30;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddGauntlet(catalog);
        AddWeapons(catalog);
        AddPlacing(catalog);
        catalog.AddForClient((PlayerEntity _) => new MusicalInstrumentState.Data(isVisible: false));
        catalog.AddForClient((PlayerEntity _) => new UtilitySlotActivatedState.Data(
            head: false, body: false, feet: false, NoHealth, NoHealth, NoHealth, NoHealth, NoHealth, NoHealth));
        catalog.AddForClient((PlayerEntity _) => new PhotoBookClientState.Data());
        catalog.Add((PlayerEntity _) => new PhotoBookServerState.Data(
            ready: false, restUrl: string.Empty, capacity: 0, photos: [], puttingPhotoInFrameId: NoEntity.Id));
    }

    private static Option<float> NoHealth => new();

    private static void AddGauntlet(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new MultiToolPlayerState.Data(
            isVisible: false, MultitoolMode.Default, salvagerBlastDamage: SalvagerDamage));
        catalog.AddForClient((PlayerEntity _) => new MultitoolSalvagerState.Data(isOn: false, isJammed: false, isEngaged: false));
        catalog.AddForClient((PlayerEntity _) => new MultitoolRepairerState.Data(isOn: false, isEngaged: false));
        catalog.AddForClient((PlayerEntity _) => new SalvagerAimerState.Data(
            lookingAt: NoEntity.Id, lookHitPoint: new Coordinates(0, 0, 0), lookDirectionEuler: new Vector3f(0, 0, 0), maxBoltDistance: SalvagerReachInMetres));
        catalog.AddForClient((PlayerEntity _) => new ScannerToolPlayerState.Data());
        catalog.AddForClient((PlayerEntity _) => new ScannerToolState.Data(
            isVisible: false,
            isLiftMode: false,
            isLifterPowered: false,
            attachLocation: new RelativeLocation(NoEntity.Id, new Vector3f(0, 0, 0), Quaternion.Identity)));
        catalog.AddForClient((PlayerEntity _) => new PlacementToolPlayerState.Data());
        catalog.AddForClient((PlayerEntity _) => new BuilderState.Data());
        catalog.AddForClient((PlayerEntity _) => new TreeCutterState.Data(treeEntityId: NoEntity.Id, sectionId: -1, aboveOrBelow: false));
        catalog.AddForClient((PlayerEntity _) => new KnowledgeClientState.Data());
    }

    private static void AddWeapons(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new PistolState.Data(isVisible: false, range: PistolRangeInMetres));
        catalog.Add((PlayerEntity _) => new PlayerPistolState.Data(RangedWeaponTypes.Undefined, ammo: 0));
        catalog.AddForClient((PlayerEntity _) => new ShotValidationRequestState.Data());
        catalog.Add((PlayerEntity _) => new ShotValidationResponseState.Data());
    }

    private static void AddPlacing(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new ItemPlacingState.Data());
        catalog.Add((PlayerEntity _) => new ItemPlacementAgentState.Data(
            placing: false, placingItemId: 0, placingType: string.Empty, consumeItemOnPlacement: false));
    }
}
