namespace WorldsAdrift.Api;

/// <summary>What the client shows next to the list of characters. The marks in the text are those of the original service.</summary>
internal static class ReleaseNotes
{
    private const string Resource = "WorldsAdrift.Api.ReleaseNotes.txt";

    public static string Text { get; } = Read();

    private static string Read()
    {
        using Stream stream = typeof(ReleaseNotes).Assembly.GetManifestResourceStream(Resource)
            ?? throw new InvalidOperationException($"'{Resource}' is missing.");
        using StreamReader reader = new(stream);
        return reader.ReadToEnd();
    }
}
