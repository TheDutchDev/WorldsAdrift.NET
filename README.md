# Worlds Adrift local server

A local server for the Worlds Adrift client (closed in 2019). It replaces the login service and the SpatialOS game server.

## What works

| Area | State |
| --- | --- |
| Login, character list, create, rename and delete characters | Works |
| Entering the world: island and player spawn, with name and appearance | Works |
| Moving around | Handled by the client. Other players do not see you yet |
| Inventory: move, split, stack, throw away, hot bar, clothing | Works. Saved per character |
| Crafting with the gauntlet: 26 schematics | Works. Crafted items cannot be placed or used yet |
| Gathering, learning schematics, crafting stations, ships, creatures, weather, loot, alliances | Not built |

The original server code was never published, so server-side behaviour has to be rebuilt from what the client expects.

## Requirements

- .NET 10 SDK, and Steam with an account that owns the game
- The older game build. The current Steam version lacks the islands. In the Steam console (`steam://open/console`):
  `download_depot 322780 322783 4624240741051053915`

Set `WORLDS_ADRIFT_DIR` if that build is not in Steam's default location. The server uses the game's own libraries from there. No game files are stored in this project.

## Play

Start the server:

```powershell
dotnet run --project src\Host
```

Then, in a second window, start the game:

```powershell
powershell -ExecutionPolicy Bypass -File play.ps1
```

The game is the original client without mods. `play.ps1` only passes launch options, which `-ShowOptions` prints. The client writes its log to `UnityClient@Windows_Data\output_log.txt` in the game folder.

Server settings are in `src/Host/appsettings.json`. Characters are saved in `src/Host/data/characters.json` and their items in `inventories.json` next to it. `StartingItems` is what a new character carries.

## Test

```powershell
dotnet test WorldsAdrift.slnx
```

`tests/EndToEnd` starts the whole server and connects with the game's original `CoreSdkDll.dll`.

## How the client connects

1. It logs in and picks a character over HTTP (`Api`).
2. Its SpatialOS library posts to `/login`, with the session token and character in the metadata.
3. The server opens a TCP port for that one client and returns it. SpatialOS messages (protobuf, each preceded by its length) go over that port (`Transport`).

## Structure

| Project | Role |
| --- | --- |
| `Domain` | Characters, entities, the inventory and the workbench. No dependencies |
| `Application` | Use cases, as handlers on an event bus |
| `GameSchema` | Starting values of the game's components, and their binary format |
| `Transport` | SpatialOS messages to and from the client |
| `Persistence` | Characters and inventories in JSON files, and the built-in catalogue of items and schematics |
| `Api` | The HTTP endpoints |
| `Host` | Wires everything together and publishes world events one at a time |

## Known limits

- **No Steam check:** the login trusts the Steam id it receives. The server therefore only listens on this PC by default.
- **Assumptions:** the original's name rules, number of character slots and spawn points are unknown. So are most stack sizes, the ids and sizes of some crafted items, and what a new character started with.

## Credits

- Component starting values and most of `items.json`: [Worlds Adrift Reborn](https://github.com/WAReborn/WorldsAdriftReborn) (MIT).
- Recipes in `schematics.json`: the [Worlds Adrift Wiki](https://worldsadrift.fandom.com) (CC BY-SA).
