# COMP2400 Adventure Game

A C# console adventure. Explore the dungeon, open its passages, and recover the Treasure.

## Clone, build, test, and run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Replace `SOURCE` with the repository URL or a local repository path.

```sh
git clone SOURCE AdventureGame
cd AdventureGame
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/AdventureGame --no-build
```

To publish a framework-dependent build, run `dotnet publish src/AdventureGame -c Release -o ./publish`, then run `dotnet ./publish/AdventureGame.dll` on a machine with the .NET 10 runtime.

## Play

Use `GO NORTH`, `GO SOUTH`, `GO EAST`, or `GO WEST` to move. The game prints all commands at startup. Commands and object names ignore letter case. Object names can contain spaces.

## Demonstration routes

Start a new game for each route. Enter each comma-separated command on its own line.

### Victory and persistent state

1. `gO EaSt`, `LOOK`, `GO UP`, `TAKE OLD COIN`, `TAKE COPPER RING`, `INVENTORY`, `DROP OLD COIN`.
2. `GO EAST`, `OPEN IRON DOOR`, `TAKE LAMP`, `USE LAMP`, `GO NORTH`, `LOOK`, `TAKE IRON KEY`. Open the Wooden Door with `OPEN WOODEN DOOR`, then traverse it with `GO WEST`, `GO EAST`.
3. `GO SOUTH`, `TAKE OLD COIN`, `OPEN IRON DOOR`, `OPEN IRON DOOR`, `INVENTORY`, `GO EAST`, `GO NORTH`. The last command fails because the lever is idle.
4. `TAKE LEVER`, `OPEN LEVER`, `USE WEAPON`, `TAKE WEAPON`, `INTERACT LEVER`, `INTERACT LEVER`, `GO WEST`, `GO EAST`, `GO NORTH`. Re-entering Storage shows the door stayed open and the lever passage persisted.
5. `TAKE POTION`, `USE POTION ON GOBLIN`, `USE LAMP ON GOBLIN`, `USE POTION`, `INVENTORY`, `GO EAST`, `USE POTION`, `INVENTORY`. Compare the inventory before and after healing.
6. `USE WEAPON`, `USE WEAPON ON TROLL`, `USE WEAPON ON GOBLIN`, `LOOK`, `GO EAST`, `GO WEST`, `GO EAST`. The Goblin stays gone.
7. `TAKE TREASURE`, `OPEN TREASURE CHEST`, `TAKE CHEST KEY`, `OPEN TREASURE CHEST`, `OPEN TREASURE CHEST`, `LOOK`, `INVENTORY`, `TAKE TREASURE`. The first open attempt fails even with the Iron Key. Victory ends the session.

### Darkness and the Grue

- **Retreat and re-lighting.** `GO EAST`, `GO NORTH`, `GO SOUTH`, `TAKE LAMP`, `GO NORTH`, `USE LAMP`, `LOOK`, `USE LAMP`, `USE LAMP`, `LOOK`, `DROP LAMP`, `LOOK`, `USE LAMP`, `TAKE LAMP`, `LOOK`, `QUIT`. The dropped lamp keeps lighting Archive and must be picked up before it can be used.
- **Nearby light and invalid input.** `GO EAST`, `TAKE LAMP`, `USE LAMP`, `DROP LAMP`, `GO NORTH`, `FLY NORTH`, `GO`, `LOOK EXTRA`, `USE ON GOBLIN`, `USE LAMP ON`, `USE LAMP ON GOBLIN ON TROLL`, `DROP MICROPHONE`. Only the final command triggers defeat.
- **Interrupted transfer.** `GO EAST`, `GO NORTH`, `TAKE BRASS TOKEN`. The Grue interrupts the transfer.
- **Wrong exit.** `GO EAST`, `TAKE LAMP`, `USE LAMP`, `GO NORTH`, `OPEN WOODEN DOOR`, `USE LAMP`, `GO WEST`. The open western passage leads somewhere, but the actual entry exit is south.
- **Dropped, switched-off lamp.** `GO EAST`, `TAKE LAMP`, `USE LAMP`, `GO NORTH`, `OPEN WOODEN DOOR`, `GO WEST`, `TAKE SPARE LAMP`, `USE SPARE LAMP`, `GO EAST`, `USE LAMP`, `DROP LAMP`, `GO WEST`, `DROP SPARE LAMP`, `GO EAST`. Try `TAKE LAMP` in the first run and `USE LAMP` in a fresh run. Both end in Grue defeat. The side alcove and Spare Lamp make this state reachable while preserving the original Gallery and Archive routes.

### Goblin defeat and voluntary exit

- **Goblin defeat.** Follow the victory route through opening the Iron Door and activating the Lever. From Storage, enter `GO NORTH`, `GO EAST`, `GO EAST`. The first east attempt wounds the player. The second ends the session.
- **Quit with light.** Start fresh and enter `QUIT`.
- **Quit in the dark.** Start fresh and enter `GO EAST`, `GO NORTH`, `QUIT`.

## Code walkthrough references

- `GO EAST` flows from `Program.Main` through parsing and `ICommand` dispatch to `GoCommand.Execute`, then to `Player.Move` and the room, door, and guard checks. The resulting feedback comes back through the command loop.
- `USE POTION` goes through `UseCommand.Execute` and the virtual `Item.Use` operation. `Potion.Use` calls `Player.Drink`, which owns health changes and inventory consumption.
- `Command` is an abstract base class. Specialized `Item` subclasses override their use behavior. `ICommand`, `IOpenable`, and `IInteractable` let the game invoke behavior through capabilities. `Room` and `Player` protect their collections behind controlled operations.

See [RTM.MD](RTM.MD) for requirements and evidence.
