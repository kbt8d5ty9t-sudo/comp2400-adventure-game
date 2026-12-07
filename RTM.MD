# Requirement Traceability Matrix

Evidence for the stable requirements in GDD v1.7.0. Tests are in `tests/AdventureGame.Tests/GameTests.cs`. Game components are in `src/AdventureGame`.

| Requirement ID | Status | Evidence | Notes |
|---|---|---|---|
| AGB-FR-001 | Implemented | World, Room.Connect | Reciprocal connections link the dungeon. |
| AGB-FR-002 | Implemented | Player.Describe, LookCommand | Visible rooms report exits, items, doors, mechanisms, creatures, and the chest. |
| AGB-FR-003 | Implemented | GoCommand, Player.Move | Passage and door checks precede movement. |
| AGB-FR-004 | Implemented | GoCommand, Player.Move | Unsupported directions, missing exits, doors, and guards produce feedback. |
| AGB-FR-005 | Implemented | Player.HasLight and Describe | A dark room hides its contents unless a local lamp is on. |
| AGB-FR-006 | Implemented | Program.Run, GoCommand, UseCommand, QuitCommand | Validation precedes the hazard. Darkness tests cover safe exceptions and interrupted commands. |
| AGB-FR-007 | Implemented | Lamp.Use, Player.HasLight | Lamp tests cover toggling and illumination after inventory transfers. |
| AGB-FR-008 | Implemented | Room.Items, World | Room item collections support zero or more items. |
| AGB-FR-009 | Implemented | Player.Take | The same reference moves from room to inventory. |
| AGB-FR-010 | Implemented | Player.Inventory and DescribeInventory | The victory test checks inventories carrying multiple items. |
| AGB-FR-011 | Implemented | Player.Drop | The persistence test checks dropping and recovering an item. |
| AGB-FR-012 | Implemented | UseCommand.Execute, Item.Use | USE dispatches through a carried item. |
| AGB-FR-013 | Implemented | Lamp, Potion, Weapon | The victory test exercises target validation, recovery, consumption, and Goblin removal. |
| AGB-FR-014 | Implemented | World, Door, TreasureChest | Iron Door and Treasure Chest start locked. Wooden Door starts closed and unlocked. |
| AGB-FR-015 | Implemented | Door.Open, TreasureChest.Open | The chest identity test and victory route verify key compatibility and retention. |
| AGB-FR-016 | Implemented | OpenCommand, IOpenable | The victory route opens the unlocked Wooden Door and retries open targets. |
| AGB-FR-017 | Implemented | InteractCommand, IInteractable, Lever | The lever connects two rooms. Repeated use reports the activated state. |
| AGB-FR-018 | Implemented | Room.Goblins, World | Rooms support multiple Goblins on separate exits. |
| AGB-FR-019 | Implemented | Goblin.Block, Program.Run | Goblin guards one exit. Grue is governed by illumination and attempted action. |
| AGB-FR-020 | Implemented | Goblin.Block, Player.SufferAttack, Weapon.Use | The Goblin defeat and victory tests cover both attacks and permanent removal. |
| AGB-FR-021 | Implemented | World, TreasureChest | The Inner Hall chest initially holds the only objective Treasure. |
| AGB-FR-022 | Implemented | TreasureChest.Open, Player.Take | The chest identity test verifies the exact item and single release. |
| AGB-FR-023 | Implemented | Program.Run, World.Create | Inventory membership of the original Treasure triggers victory. |
| AGB-FR-024 | Implemented | Program.Run, Player.Defeat and SufferAttack | A shared end condition handles Grue and Goblin defeat. |
| AGB-FR-025 | Implemented | QuitCommand, Program.Run | Quit tests cover light and darkness. |
| AGB-RULE-001 | Implemented | World, Player.Take and Drop, TreasureChest.Open | World placement and transfers preserve object identity. |
| AGB-RULE-002 | Implemented | Player.Take and Drop | Transfers remove the item from its previous collection. |
| AGB-RULE-003 | Implemented | GameTests.ChangesPersistOnReturnVisits | Door, lever, loot, and defeated Goblin states survive room revisits. |
| AGB-RULE-004 | Implemented | OpenCommand, InteractCommand, UseCommand | Capability and target checks yield ordinary failure after hazard validation. |
| AGB-RULE-005 | Implemented | ICommand, IOpenable, Item.Use | Implementations vary by command, openable object, and item type. |
| AGB-NFR-001 | Implemented | Program.Main and Run | The console accepts commands and displays gameplay feedback. |
| AGB-NFR-002 | Implemented | Program.Run, Commands, Player | Feedback reports each outcome. |
| AGB-NFR-003 | Implemented | ICommand.TryParse, UseCommand.TryParse, GameTests | Unknown verbs, malformed syntax, and unavailable targets are covered. |
| AGB-NFR-004 | Implemented | README.MD, GameTests | Repeatable command routes cover victory, both defeats, persistence, and quit. |
| AGB-NFR-005 | Implemented | AdventureGame.sln, README.MD | The .NET 10 solution includes build, test, run, and publish commands. |
| AGB-NFR-006 | Implemented | Command.Interrupted, GoCommand, DropCommand, InventoryCommand | Movement, dropping, and inventory have distinct defeat messages. |
