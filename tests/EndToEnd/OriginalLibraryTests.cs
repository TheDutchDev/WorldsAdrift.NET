using System.Security.Cryptography;

namespace WorldsAdrift.EndToEnd;

/// <summary>The other tests in this project only mean something when they run against the library the game shipped with.</summary>
public sealed class OriginalLibraryTests
{
    private const string OriginalSha256 = "82CCCA1DABF4467A74AEEFE9896C1BFF20FACA7E91AA3371108E601F1B76F049";

    [Fact]
    public void The_tests_use_the_library_the_game_shipped_with()
    {
        byte[] library = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "CoreSdkDll.dll"));

        Assert.Equal(OriginalSha256, Convert.ToHexString(SHA256.HashData(library)));
    }
}
