namespace WorldsAdrift.Domain.World;

/// <summary>Something that one player at a time can use.</summary>
public interface IOccupiable
{
    PlayerEntity? User { get; set; }

    bool IsFreeFor(PlayerEntity player);
}
