namespace WorldsAdrift.Domain.Social;

[Flags]
public enum RankPermissions
{
    None = 0,
    EditGroup = 1,
    EditMessageOfTheDay = 2,
    LeaderChat = 4,
    EditRanks = 8,
    EditMembers = 16,
    EditOfficerNote = 32,
    ReadOfficerNote = 64,
    All = EditGroup | EditMessageOfTheDay | LeaderChat | EditRanks | EditMembers | EditOfficerNote | ReadOfficerNote,
}
