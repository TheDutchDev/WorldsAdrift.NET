namespace WorldsAdrift.Application.World;

/// <summary>Translates how the client tells that its player is complete, and how the server lets the player begin.</summary>
public interface ILoadingProtocol
{
    bool ReadIsLoaded(ComponentPayload update);

    /// <summary>Holds the player in place until <see cref="Begin"/>.</summary>
    ComponentPayload Pause();

    /// <summary>Ends the loading screen.</summary>
    IReadOnlyList<ComponentPayload> Begin();
}
