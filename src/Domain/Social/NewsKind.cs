namespace WorldsAdrift.Domain.Social;

/// <summary>What happened to a crew or alliance. The client has a text for each of these.</summary>
public enum NewsKind
{
    Change,
    PlayerRemoved,
    Deletion,
    InviteAccepted,
    InviteRejected,
    InviteCancelled,
    InviteCreated,
    ApplicationAccepted,
    ApplicationRejected,
    ApplicationCancelled,
    ApplicationCreated,
    Creation,
}
