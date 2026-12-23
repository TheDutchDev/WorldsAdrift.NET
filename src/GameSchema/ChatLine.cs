namespace WorldsAdrift.GameSchema;

/// <summary>The JSON in which clients write and read chat messages.</summary>
internal sealed record ChatLine(string Channel, string Message, string FromName, string FromMembershipUid, long Unique, long FromId);
