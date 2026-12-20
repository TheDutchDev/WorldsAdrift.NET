namespace WorldsAdrift.Application.World.Leaving;

/// <summary>What a client can ask when its player wants to leave.</summary>
public enum LeaveRequest
{
    /// <summary>The player opened the logout window, which counts down.</summary>
    StartCountdown,

    /// <summary>The countdown is over and the player goes back to the character screen.</summary>
    LogOut,

    /// <summary>The countdown is over and the game closes.</summary>
    Exit,
}
