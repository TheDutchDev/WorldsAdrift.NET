using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A client asks an entity to do something, and waits for the answer.</summary>
/// <param name="Client">Who asks.</param>
/// <param name="Request">The number that the answer must have.</param>
/// <param name="Target">The entity.</param>
/// <param name="Command">What it should do.</param>
public sealed record CommandReceived(ClientId Client, uint Request, EntityId Target, ComponentPayload Command);
