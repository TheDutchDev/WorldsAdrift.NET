namespace WorldsAdrift.Application.World.Moving;

public interface IMovementProtocol
{
    Movement ReadMovement(ComponentPayload update);
}
