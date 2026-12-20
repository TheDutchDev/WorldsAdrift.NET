namespace WorldsAdrift.Application.World.Events;

public sealed record HotBarSlotSelected(PlayerSession Session, int Slot);
