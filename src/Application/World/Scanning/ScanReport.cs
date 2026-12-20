using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Scanning;

public sealed record ScanReport(ScanText Text, ScanOutcome Outcome = ScanOutcome.Information, int KnowledgeGained = 0);
