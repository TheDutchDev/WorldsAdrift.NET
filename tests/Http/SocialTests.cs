using System.Net;
using Newtonsoft.Json.Linq;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.Http;

public sealed class SocialTests : IDisposable
{
    private const string Region = "local";

    private readonly ServerFactory _server = new();

    [Fact]
    public async Task A_crew_grows_by_inviting_players_by_name()
    {
        SocialClient ayla = await Enter("Ayla");
        SocialClient bram = await Enter("Bram");

        string crew = (await ayla.Ask(HttpMethod.Post, "crews", new JObject { ["name"] = ayla.Uid, ["leaderCharacterUid"] = ayla.Uid }))["uid"]!.ToString();
        string found = (await ayla.Send(HttpMethod.Get, "screenname%2Ffind%2FBram"))["screenname"]!["characterUid"]!.ToString();
        Assert.Equal(bram.Uid, found);
        JToken invite = await ayla.Ask(HttpMethod.Post, "memberships/invite", Join(crew, bram.Uid, "crew_member", ayla.Uid));
        Assert.Equal("Bram", invite["character"]!["name"]!.ToString());

        JToken waiting = Assert.Single((await bram.Ask(HttpMethod.Get, $"memberships/invites/character/{bram.Uid}"))["items"]!);
        Assert.Equal(("new", "crew_member", "Ayla"), (waiting["status"]!.ToString(), waiting["targetType"]!.ToString(), waiting["inviter"]!["name"]!.ToString()));
        await bram.Ask(HttpMethod.Put, $"memberships/invite/accept/{waiting["id"]}/{bram.Uid}/{Region}");

        Assert.Equal(crew, (await bram.Ask(HttpMethod.Get, $"memberships/character/{bram.Uid}"))["crew"]!["targetId"]!.ToString());
        Assert.Equal(["Ayla", "Bram"], (await ayla.Ask(HttpMethod.Get, $"memberships/crew/{crew}")).Select(member => member["member"]!["name"]!.ToString()));
        Assert.Equal(ayla.Uid, (await bram.Ask(HttpMethod.Get, $"crew/{Region}/{crew}"))["leaderCharacterUid"]!.ToString());
        Assert.Empty((await ayla.Ask(HttpMethod.Get, $"memberships/invites/crew/{crew}"))["items"]!);
    }

    [Fact]
    public async Task An_alliance_can_be_found_joined_and_managed()
    {
        SocialClient ayla = await Enter("Ayla");
        SocialClient bram = await Enter("Bram");
        string alliance = (await ayla.Ask(HttpMethod.Post, "alliance", new JObject { ["name"] = "The Cardinals", ["description"] = "We fly" }))["uid"]!.ToString();

        JToken results = await bram.Ask(HttpMethod.Get, $"alliance/search/{Region}?term=cardinal");
        JToken info = Assert.Single(await bram.Ask(HttpMethod.Post, $"alliance/{Region}/batch", new JObject { ["batch"] = results }));
        Assert.Equal(("The Cardinals", "We fly", 1), (info["name"]!.ToString(), info["description"]!.ToString(), info["memberCount"]!.Value<int>()));

        JToken application = await bram.Ask(HttpMethod.Post, "memberships/join", Join(alliance, bram.Uid, "alliance_member", inviter: null));
        await ayla.Ask(HttpMethod.Put, $"memberships/invite/accept/{application["id"]}/{bram.Uid}/{Region}");
        JToken rank = await ayla.Ask(HttpMethod.Post, "rank", new JObject
        {
            ["target"] = alliance, ["name"] = "Officer", ["editable"] = true, ["permissions"] = new JArray("edit_members", "edit_group"),
        });
        await ayla.Ask(HttpMethod.Patch, $"memberships/character/{bram.Uid}/{alliance}", new JObject { ["rankUid"] = rank["uid"] });
        JToken member = (await ayla.Ask(HttpMethod.Get, $"memberships/alliance/{alliance}"))["items"]!.Single(item => item["memberId"]!.ToString() == bram.Uid);
        Assert.Equal(rank["uid"], member["rankId"]);
        Assert.Equal(["leader", "member", "member"], (await bram.Ask(HttpMethod.Get, $"ranks/{alliance}")).Select(item => item["rankType"]!.ToString()));

        await ayla.Ask(HttpMethod.Delete, $"memberships/alliance/{alliance}/{bram.Uid}");
        Assert.Equal(JTokenType.Null, (await bram.Ask(HttpMethod.Get, $"memberships/character/{bram.Uid}"))["alliance"]!.Type);
    }

    [Fact]
    public async Task Refusals_carry_a_code_that_the_game_can_translate()
    {
        SocialClient ayla = await Enter("Ayla");
        SocialClient bram = await Enter("Bram");
        await ayla.Ask(HttpMethod.Post, "alliance", new JObject { ["name"] = "The Cardinals" });

        JToken refusal = await bram.Send(HttpMethod.Post, "alliance", new JObject { ["name"] = "The Cardinals" });

        Assert.False(refusal["success"]!.Value<bool>());
        Assert.Equal("duplicate_alliance_name", refusal["errorCode"]!.ToString());
        Assert.False((await bram.Send(HttpMethod.Get, "screenname%2Ffind%2FNobody"))["success"]!.Value<bool>());
    }

    [Fact]
    public async Task Nobody_speaks_for_the_character_of_someone_else()
    {
        SocialClient ayla = await Enter("Ayla");
        SocialClient bram = await Enter("Bram");

        Assert.Equal(HttpStatusCode.NotFound, await ayla.StatusAs(bram.Uid, HttpMethod.Get, $"memberships/character/{bram.Uid}"));
    }

    public void Dispose() => _server.Dispose();

    private static JObject Join(string group, string character, string type, string? inviter) => new()
    {
        ["targetId"] = group, ["character"] = character, ["targetType"] = type, ["inviter"] = inviter, ["region"] = Region,
    };

    private async Task<SocialClient> Enter(string name)
    {
        GameClient lobby = new(_server.CreateClient());
        await lobby.LogIn($"steam-{name}");
        return new SocialClient(lobby, (await lobby.CreateCharacter(name)).characterUid!);
    }
}
