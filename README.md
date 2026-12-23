# Worlds Adrift local server

A local server for the Worlds Adrift client (closed in 2019). It replaces the login service and the SpatialOS game server.

## What works

| Area | State |
| --- | --- |
| Login, character list, create, rename and delete characters | Works |
| Entering the world, moving around, seeing other players | Works |
| Inventory, hot bar, clothing | Works. Saved per character |
| Crafting with the gauntlet | Works |
| Metals and their quality | The metal in each slot improves other qualities of a ship part. The crafting screen shows the result before you build |
| Gathering fuel, metal and wood | Works. Trees fall, rocks burst, loose things roll down the island |
| Scanning, gaining knowledge at databanks and spending it in the knowledge tree | Works. Schematics also come from chests |
| Clothing dyes, ship paint, ciphers | Work. Paint colours decks and panels, ciphers change the statistics of a schematic |
| Gear: gliders, lamps, stasis packs and so on | Works, and wears out with use |
| Placing storage, campfires, crafting stations and shipyards; loot chests | Works. Better loot in higher tiers |
| Marauder treasure | A compass from a chest points to another island. Placed there, it opens a treasure chest |
| Lore pieces for the log book | Work after you install their texts, see below |
| Ships: hull design, parts, lifting, steering, sails, engines and fuel | Works. A ship without a pilot docks at a free shipyard near it. Ships take damage, can be repaired, and break apart. Engines overheat |
| Ship extras | Moonshine boosts engines, a shard makes the core throw off whoever hangs on the ship, a loom and stove work on board, chairs are there to sit on, and there are 20 legendary engines |
| Ship blueprints | Work. Save a docked ship in the shipyard and build it again |
| Ship ownership | Registering at a personal reviver makes you an owner. You can wake up on your ship |
| Bombs, atlas lifters, pulling with the rope, pushing | Work |
| Territory control | Alliances claim islands of the Remnants and the Badlands with a tower |
| Health, food and bandages, dying and reviving | Works. Your belt and what you wear stay with you. The backpack stays behind in a bag for two hours |
| Creatures: manta rays and thuntomites | Work. They drop meat, which you can cook |
| The world | 255 islands in 21 regions of 4 tiers, and Haven, the island for new characters with its tutorial |
| Weather walls | Wind rifts, storms with lightning, and sandstorms lie between the regions. They push and damage ships |
| Storms below islands | Lightning strikes loose ship parts, abandoned ships and shipyards |
| Player versus player | Pistols, cannons and swivel guns, everywhere or only in the Badlands |
| Turrets | Guard islands against everybody |
| Crews and alliances | Work, with chat, the crew beacon and the alliance radio |

Turrets with ropes or electricity are not built: this last version of the client has them switched off. Creatures stay, although the last update removed them.

### Good to know

- **Learn "Shipbuilding" first.** The client does not open crafting stations and shipyards before that. Databanks on the island give knowledge.
- **New characters craft their scanner in the tutorial,** from 200 metal, and put it on in the character tab. Characters who left Haven always have one.
- **The tutorial goes on where you left it.** Only steps in a window, such as filling a schematic, begin again with opening that window.
- **Watch the heat.** An engine with much power and a low overheat limit stops after a while at full throttle, and needs minutes to cool down. A casing and propeller of silver, copper, bronze or nickel help. So does half throttle.
- **A shipyard needs space:** about 9 metres free on all sides.
- **Ships do not rise at first.** The client learns the rules for that up to 30 seconds after you enter the world.
- **Ships return to a free shipyard** within 35 metres when nobody is on board.
- **Register at a personal reviver on your ship.** An owned ship leaves the world with its owner. A ship without owners that is not docked disappears after 48 hours of play.
- **Repair your shipyard with metal** after storms, or it breaks.
- **Weather walls need a strong ship.** A wind rift takes about 60 engine power, a storm about 120. Sand wears everything down, and wind rifts tear open sails. A light ship without wings gets turned along the wall: use a heavy hull with upright wings as rudders, and keep steering.
- **The wall at the world's end** blows you along it for kilometres.
- **A docked ship** obeys only its owners and the members of its shipyard. That goes for the radio too.
- **Manta rays throw you off** more than they hurt you. The client only counts damage while you move.
- **The one at the helm or a gun stands firm.** Everybody else can be thrown off the ship.
- **Turrets** do not see the places where players arrive, and none are placed near what players have built. Belial and Sethodines House are too small for any.

The original server code was never published, so server-side behaviour has to be rebuilt from what the client expects.

### Physics

The original servers ran extra copies of the game to calculate falling and collisions. This server does that itself, with [BepuPhysics](https://github.com/bepu/bepuphysics2). It reads the ground of an island from your copy of the game when somebody comes near. Shapes, masses and friction are those of the game. Measured against the original program, a tree and a fuel pod fell the same way. Things that roll for long end up somewhere else.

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

### Lore pieces

The old writings belong to the makers of the game, so they are not in this project. Without them, chests simply do not contain any. This script copies them from the fan wiki to `src/Host/data/lore.json` on your computer. Restart the server afterwards.

```powershell
powershell -ExecutionPolicy Bypass -File fetch-lore.ps1
```

### Settings

Server settings are in `src/Host/appsettings.json`. Everything is saved in `src/Host/data`: characters, their items, knowledge, quests, the hints they have seen, hull designs and blueprints, crews and alliances, placed items, bags and ships. Bombs, lifters and compasses that are placed somewhere are gone after a restart.

| Setting | Meaning |
| --- | --- |
| `World:StartingItems` | What a new character carries. Does not change existing characters |
| `World:StartingIsland` | The id of the island for new characters. Haven by default |
| `World:KnowledgeMultiplier` | How many times as much databanks teach as in the original. 1 by default |
| `World:WarRules` | Where players can hurt each other: `Everywhere` (default) or `OnlyInTheBadlands`, like the original's PvE servers |
| `Resources:ShortestCalm`, `Resources:LongestCalm` | The time between storms below an island. 45 to 60 minutes by default |
| `Resources:TreeRegrowth` | How long it takes before a tree grows back. 20 minutes by default |
| `Resources:DebrisLifetime` | How long pieces of trees and rocks lie around. 15 minutes by default |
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
- **Measured by players:** how many points schematics have, what they cost, what they are called, what every metal and quality does in an engine and a sky core, how heavy parts are, how fast ships fly, how much fuel engines use, and when they overheat. These numbers are from before the last update.
- **Assumptions:** the original's rules ran on servers that are gone. These are estimates, based on the client and the wiki:
  - World: places of trees, deposits, chests, databanks, turrets and creatures on an island, the wind.
  - Metals: how much the last update changed them. Only the direction was published. Also what they do in wings and guns, and what wood does.
  - Weather walls: their width and exact strength, and the damage they do. Their places come from the community's map.
  - Fighting: range, heat and loading time of ship guns, and everything about turrets.
  - Loot: the chances per tier, what scrapping gives, what a lore piece teaches, and what is in Marauder treasure, how near its place you have to be and how long it stays.
  - Amounts: hits per rock, wood per tree, chest contents, stack sizes, starting items, the size of storage boxes, food values.
  - Ships: strength of wings and sails, hull costs, collision sizes.
  - Legendary engines: their looks and statistics. No list of them was ever published. Also the cost of Marauder furniture.
  - Storms, towers, bombs and lifters: their strength and damage.
  - Gear: how long it lasts.
  - Dying: how far away you can wake up for free, how many far revivals a day, and how long a bag stays.
  - Survival: healing speed, how deep you can fall, creature health and numbers, chat distance.
  - Characters: name rules and the number of slots.

## Licence

The code is open source under the [MIT licence](LICENSE). What came from others is listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) and below.

This is a fan project. It is not made or approved by Bossa Studios. The licence does not cover Worlds Adrift itself: the game, its name, its files and the names and descriptions taken from it belong to their owners. You need your own copy of the game.

## Credits

- Component starting values and most of `items.json`: [Worlds Adrift Reborn](https://github.com/WAReborn/WorldsAdriftReborn) (MIT).
- Names, places, tiers, metals and woods of the islands and the places of the walls in `world.json`: the map of the Cardinal Guild, made with data from Bossa Studios. It has no licence; only facts are used.
- Recipes in `schematics.json`: the [Worlds Adrift Wiki](https://worldsadrift.fandom.com) (CC BY-NC-SA), of which only facts are used: names, materials and amounts.
- What players measured, of which only facts are used: the sheets of Gouki, Ryu_Khan, Fureniku and Demodraco, the names of parts by Machine Maker, Node and jamesm2w, [engine-roller](https://github.com/jamesm2w/engine-roller), [Worlds-Adrift-Engine-Science](https://github.com/looy3/Worlds-Adrift-Engine-Science), [WAEngenius](https://github.com/Wolkenreiter/WAEngenius), [the calculators of rawkit1](https://github.com/rawkit1/rawkit1.github.io), and the [Japanese wiki](https://wikiwiki.jp/worldsadrift/Engines).
