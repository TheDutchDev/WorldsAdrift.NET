namespace WorldsAdrift.Domain.Characters;

public sealed class NoFreeCharacterSlotException(int unlockedSlots)
    : Exception($"All {unlockedSlots} character slots are in use.");
