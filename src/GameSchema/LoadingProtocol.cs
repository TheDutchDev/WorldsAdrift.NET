using Improbable.Corelib.Worker.Checkout;
using Improbable.Corelibrary.Activation;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.GameSchema;

internal sealed class LoadingProtocol : ILoadingProtocol
{
    public bool ReadIsLoaded(ComponentPayload update) =>
        ((EntityLoadingResponse.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).loaded is { HasValue: true, Value: true };

    public ComponentPayload Pause() => Payload.Of(new Activated.Update().SetIsActive(false));

    public IReadOnlyList<ComponentPayload> Begin() =>
    [
        Payload.Of(new EntityLoadingControl.Update().SetLoadedState(EntityLoadingControlData.EntityLoadingStates.Loaded)),
        Payload.Of(new Activated.Update().SetIsActive(true)),
    ];
}
