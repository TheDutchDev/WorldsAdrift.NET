using Microsoft.AspNetCore.Http;
using WorldsAdrift.Api.Responses.Social;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Api;

/// <summary>Wraps what the crew and alliance requests return. The client expects refusals as a successful reply too.</summary>
internal static class SocialAnswer
{
    private static readonly Dictionary<SocialRefusal, string> Codes = new()
    {
        [SocialRefusal.NotAllowed] = "auth_failed",
        [SocialRefusal.UnknownGroup] = "invalid_entity_id",
        [SocialRefusal.AllianceFull] = "alliance_at_capacity",
        [SocialRefusal.CrewFull] = "crew_at_capacity",
        [SocialRefusal.AlreadyInCrew] = "already_a_member",
        [SocialRefusal.AlreadyInAlliance] = "already_in_alliance",
        [SocialRefusal.NameTaken] = "duplicate_alliance_name",
        [SocialRefusal.InvalidName] = "invalid_name",
        [SocialRefusal.AlreadyInvited] = "existing_invite",
        [SocialRefusal.TooManyInvites] = "invite_limit_met",
        [SocialRefusal.UnknownInvite] = "invite_not_found",
        [SocialRefusal.OwnInvite] = "self_invite",
        [SocialRefusal.FixedRank] = "uneditable_rank",
        [SocialRefusal.UnknownPlayer] = "invalid_entity_pair",
    };

    public static async ValueTask<object?> Wrap(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return new SocialReply(Success: true) { Data = await next(context) };
        }
        catch (SocialRefusedException refusal)
        {
            return new SocialReply(Success: false) { ErrorCode = Codes[refusal.Reason] };
        }
    }
}
