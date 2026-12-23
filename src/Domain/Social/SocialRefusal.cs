namespace WorldsAdrift.Domain.Social;

/// <summary>Why something with a crew or alliance is not possible. The client has a text for each of these.</summary>
public enum SocialRefusal
{
    NotAllowed,
    UnknownGroup,
    AllianceFull,
    CrewFull,
    AlreadyInCrew,
    AlreadyInAlliance,
    NameTaken,
    InvalidName,
    AlreadyInvited,
    TooManyInvites,
    UnknownInvite,
    OwnInvite,
    FixedRank,
    UnknownPlayer,
}
