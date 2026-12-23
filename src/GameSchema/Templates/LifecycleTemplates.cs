using Bossa.Travellers.Player;
using Improbable.Collections;
using Improbable.Corelib.Worker.Checkout;
using Improbable.Corelibrary.Activation;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>Health, dying and leaving, and the activation state that ends the loading screen.</summary>
internal sealed class LifecycleTemplates : IComponentTemplates
{
    /// <summary>What the client shows until the player dies for the first time.</summary>
    private const int RandomRevivals = 2;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlayerEntity player) => new HealthState.Data(
            health: player.Health.Points,
            maxHealth: Health.Full,
            alive: player.Health.IsAlive,
            invulnerableTime: 0,
            autoRecover: true,
            entitiesToNotifyOfDeath: [],
            impactDamageMultiplier: 1,
            totalDamageMultiplier: 1));
        catalog.Add((PlayerEntity _) => new PlayerBuffState.Data(buffList: []));
        catalog.Add((PlayerEntity player) => new Activated.Data(isActive: player.IsActive, activateRequested: true, activationCallbacksPending: 0));
        catalog.Add((PlayerEntity _) => new PlayerActivationState.Data(playerActive: true, lastActiveTime: 0, lastDeactiveTime: 0));
        catalog.Add((PlayerEntity player) => new EntityLoadingControl.Data(
            player.IsActive ? EntityLoadingControlData.EntityLoadingStates.Loaded : EntityLoadingControlData.EntityLoadingStates.Requested,
            tries: 0,
            maxTries: 5,
            retryWait: 100,
            triggerCallbackOnTimeout: false,
            entities: []));
        catalog.AddForClient((PlayerEntity _) => new EntityLoadingResponse.Data(loaded: false));
        catalog.Add((PlayerEntity _) => new RespawnState.Data(
            waitingRespawn: false,
            waitingRespawnParent: NoEntity.Id,
            respawnIsland: string.Empty,
            nearestRespawnCount: 0,
            randomRespawnsRemaining: RandomRevivals,
            nearestRespawnResetTime: 0,
            randomRespawnResetTime: 0,
            deathCount: 0,
            reviver: new Option<ReviverData>(),
            pendingReviverRequest: new Option<PendingReviverRequestData>(),
            teleportRequest: 0,
            waitingForRespawnDecision: false));
        catalog.AddForClient((PlayerEntity _) => new RespawnClientState.Data());
        catalog.AddForClient((PlayerEntity _) => new LogoutState.Data(tick: 0, cleanLogout: false, requestingLoggingOut: false));
        catalog.Add((PlayerEntity _) => new ServerLogoutState.Data(hasLoggedOut: false, isLoggingOutShip: false));
    }
}
