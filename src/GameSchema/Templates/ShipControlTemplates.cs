using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Ship;
using Bossa.Travellers.Ship.Lock;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>How a player designs, steers and locks ships.</summary>
internal sealed class ShipControlTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new ShipControlInput.Data(shipAxes: new Vector3f(0, 0, 0), vertical: 0, throttle: 0));
        catalog.AddForClient((PlayerEntity _) => new TurretControlInput.Data(lookAt: new Coordinates(0, 0, 0)));
        catalog.AddForClient((PlayerEntity _) => new ShipHullAgentClientState.Data());
        catalog.AddForClient((PlayerEntity _) => new PlayerShipBlueprintInteractionState.Data());
        catalog.Add((PlayerEntity _) => new GsimShipBlueprintInteractionState.Data(new Option<ShipBlueprintList>(), busy: false));
        catalog.AddForClient((PlayerEntity _) => new UnlockingAgentClientState.Data());
        catalog.Add((PlayerEntity _) => new UnlockingAgentState.Data());
    }
}
