using Bossa.Travellers.Items;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;

namespace WorldsAdrift.GameSchema;

internal sealed class MealProtocol : IMealProtocol
{
    public bool ReadBite(ComponentPayload update) =>
        ((FoodStateClient.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).consumedSomeFood.Count > 0;

    public ComponentPayload DescribeRest(int amount) => Payload.Of(new FoodState.Update().SetAmountLeft(amount));
}
