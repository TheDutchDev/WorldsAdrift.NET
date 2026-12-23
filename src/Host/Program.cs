using WorldsAdrift.Api;
using WorldsAdrift.Host;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddLobbyServer(builder.Configuration);
bool worldEnabled = builder.Configuration.GetValue("World:Enabled", defaultValue: true);
if (worldEnabled)
{
    builder.Services.AddWorldServer(builder.Configuration);
}

WebApplication app = builder.Build();
app.UseExceptionHandler();
app.MapAccounts().MapCharacters().MapCharacterSearch().MapAlliances().MapCrews().MapMemberships().MapStatus();
if (worldEnabled)
{
    app.MapWorld();
}
app.Run();

public partial class Program;
