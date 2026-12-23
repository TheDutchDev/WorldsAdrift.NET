namespace WorldsAdrift.Application.World.Events;

/// <summary>A player learned something from the knowledge tree.</summary>
public sealed record KnowledgeSpent(PlayerSession Session);
