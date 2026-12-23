namespace WorldsAdrift.Domain.Characters;

/// <summary>
/// The quests of a character, which include the tutorial. Their contents and rules are in the client, which only asks the
/// server to remember this.
/// </summary>
/// <param name="Running">In the order in which they began. The client shows the last one.</param>
/// <param name="Completed">Which quests are done.</param>
public sealed record QuestLog(IReadOnlyList<QuestProgress> Running, IReadOnlyList<int> Completed)
{
    public static QuestLog Empty { get; } = new([], []);

    /// <summary>Completes quests, whether they were running or never began.</summary>
    public QuestLog Finish(IReadOnlyCollection<int> quests) =>
        new([.. Running.Where(progress => !quests.Contains(progress.Quest))], [.. Completed.Union(quests)]);
}
