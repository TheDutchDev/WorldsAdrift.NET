# Worlds Adrift local server

A local server for the Worlds Adrift client (closed in 2019). It replaces the login service and the SpatialOS game server.

## What works

| Area | State |
| --- | --- |
| Login, character list, create, rename and delete characters | Works |
| Entering the world, moving around, seeing other players | Works |
| Inventory, hot bar, clothing | Works. Saved per character |
| Crafting with the gauntlet | Works |
| Gathering fuel, metal and wood | Works. Trees fall, rocks burst, loose things roll down the island |
| Scanning, gaining knowledge at databanks and spending it in the knowledge tree | Works. Some nodes teach nothing yet |
| Placing storage, campfires, crafting stations and shipyards; loot chests | Works. Saved per island |
| Ships: hull design, parts, lifting, steering, sails, engines and fuel | Works. Saved per island |
| Health, food and bandages, dying and reviving | Works. You keep your items, and wake up at the spawn point |
| Creatures: manta rays and thuntomites | Work. They drop meat, which you can cook |
| Pistols | Work, against creatures and players |
| Weather | A wind that slowly changes. No storms |
| Chat | Works nearby |
| Alliances, crews, schematics as loot, other islands | Not built |

### Good to know

- **Learn "Shipbuilding" first.** The client does not open crafting stations and shipyards before that. Databanks on the island give knowledge.
- **A shipyard needs space:** about 9 metres free on all sides.
- **Ships do not rise at first.** The client learns the rules for that up to 30 seconds after you enter the world.
- **Ships return to a free shipyard** within 35 metres when nobody is on board.
- **Pistols and bullets** are crafted.

The original server code was never published, so server-side behaviour has to be rebuilt from what the client expects.

### Physics

The original servers ran extra copies of the game to calculate falling and collisions. This server does that itself, with [BepuPhysics](https://github.com/bepu/bepuphysics2). It reads the ground of the island from your copy of the game when it starts. Shapes, masses and friction are those of the game. Measured against the original program, a tree and a fuel pod fell the same way. Things that roll for long end up somewhere else. Placed items have no collision on the server.

## Requirements

- .NET 10 SDK, and Steam with an account that owns the game
- The older game build. The current Steam version lacks the islands. In the Steam console (`steam://open/console`):
  `download_depot 322780 322783 4624240741051053915`

Set `WORLDS_ADRIFT_DIR` if that build is not in Steam's default location. The server uses the game's own libraries and island from there. After a build, the setting `Game:Directory` can point to another place for the island. No game files are stored in this project.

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

Server settings are in `src/Host/appsettings.json`. Everything is saved in `src/Host/data`: characters, their items, knowledge and hull designs, and the placed items and ships of the island.

| Setting | Meaning |
| --- | --- |
| `World:StartingItems` | What a new character carries. Does not change existing characters |
| `World:KnowledgePerDatabank` | 500 by default. The original gave 25, with many more islands to visit |
| `Creatures:TimeToReplace` | How long it takes before a killed creature is replaced. 15 minutes by default |

Items, recipes, creatures and so on are JSON files in `src/Persistence/Catalogue`.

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
| `Physics` | Falling, flying and collisions, with BepuPhysics |
| `GameFiles` | Reads the ground of an island from the game's files |
| `Transport` | SpatialOS messages to and from the client |
| `Persistence` | What is saved in JSON files, and the built-in catalogue of items, schematics, ship parts, creatures and so on |
| `Api` | The HTTP endpoints |
| `Host` | Wires everything together and publishes world events one at a time |

## Known limits

- **No Steam check:** the login trusts the Steam id it receives. The server therefore only listens on this PC by default.
- **Assumptions:** the original's rules ran on servers that are gone. These are estimates, based on the client and the wiki:
  - World: places of trees, deposits, chests and creatures, spawn points, the wind.
  - Amounts: hits per rock, wood per tree, chest contents, stack sizes, starting items, the size of storage boxes, food values.
  - Ships: strength and fuel use of engines, wings and sails, hull costs, the ranges of random part statistics, collision sizes.
  - Survival: healing speed, how deep you can fall, creature health and numbers, chat distance.
  - Characters: name rules and the number of slots.

## Credits

- Component starting values and most of `items.json`: [Worlds Adrift Reborn](https://github.com/WAReborn/WorldsAdriftReborn) (MIT).
- Recipes in `schematics.json`: the [Worlds Adrift Wiki](https://worldsadrift.fandom.com) (CC BY-SA).
