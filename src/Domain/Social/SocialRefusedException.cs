namespace WorldsAdrift.Domain.Social;

public sealed class SocialRefusedException(SocialRefusal reason) : Exception(reason.ToString())
{
    public SocialRefusal Reason { get; } = reason;
}
