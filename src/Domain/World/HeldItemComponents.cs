namespace WorldsAdrift.Domain.World;

/// <summary>The components of an item in someone's hand that have a special role between server and client.</summary>
public static class HeldItemComponents
{
    /// <summary>FoodStateClient: the client tells through it that the player ate.</summary>
    public static ComponentId Eating { get; } = new(4336);
}
