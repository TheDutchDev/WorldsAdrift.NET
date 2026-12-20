namespace WorldsAdrift.Application.World.Scanning;

public enum ScanOutcome
{
    /// <summary>The scanner only tells what it sees.</summary>
    Information,

    /// <summary>The player gained knowledge.</summary>
    Learned,

    /// <summary>The player already gained all there is to know.</summary>
    AlreadyKnown,
}
