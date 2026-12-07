using Xunit;

namespace AdventureGame.Tests;

public sealed class GameTests
{
    private static readonly string[] ToStorage =
    [
        "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
        "GO SOUTH", "OPEN IRON DOOR", "GO EAST"
    ];

    private static string Play(params string[] commands)
    {
        using StringReader input = new(string.Join(Environment.NewLine, commands));
        using StringWriter output = new();
        Program.Run(input, output);
        return output.ToString();
    }

    [Fact]
    public void BaselineAdventureWinsAfterHealingAndDefeatingTheGoblin()
    {
        string output = Play(
            "gO eAsT", "GO UP", "TAKE OLD COIN", "TAKE COPPER RING", "INVENTORY",
            "DROP OLD COIN", "GO EAST", "OPEN IRON DOOR", "TAKE LAMP", "USE LAMP",
            "GO NORTH", "TAKE IRON KEY", "OPEN WOODEN DOOR", "GO WEST", "GO EAST",
            "GO SOUTH", "OPEN IRON DOOR", "INVENTORY", "GO EAST", "GO NORTH",
            "TAKE LEVER", "TAKE WEAPON", "INTERACT LEVER", "INTERACT LEVER", "GO NORTH",
            "TAKE POTION", "USE POTION ON GOBLIN", "USE LAMP ON GOBLIN", "USE POTION", "INVENTORY", "GO EAST", "USE POTION",
            "USE WEAPON", "USE WEAPON ON TROLL", "USE WEAPON ON GOBLIN", "GO EAST",
            "TAKE TREASURE", "OPEN TREASURE CHEST", "TAKE CHEST KEY", "OPEN TREASURE CHEST",
            "OPEN TREASURE CHEST", "LOOK", "INVENTORY", "TAKE TREASURE", "QUIT");

        string[] milestones =
        [
            "Unknown direction", "Inventory: Old Coin, Copper Ring", "You drop the Old Coin",
            "Iron Door blocks", "Iron Door is locked", "You open the Wooden Door", "Alcove",
            "You open the Iron Door", "Inventory: Copper Ring, Lamp, Iron Key", "There is no exit north",
            "no collectible LEVER", "A passage opens north", "Lever is already activated",
            "Potion does not take a target", "Lamp does not take a target", "You do not need a Potion", "Inventory: Copper Ring, Lamp, Iron Key, Weapon, Potion",
            "wounds you", "healthy again", "Choose a target", "no TROLL", "You defeat the GOBLIN",
            "no collectible TREASURE", "Treasure Chest is locked", "You open the Treasure Chest",
            "Treasure Chest is already open", "Items: Treasure",
            "Inventory: Copper Ring, Lamp, Iron Key, Weapon, Chest Key", "Victory!"
        ];

        int position = 0;
        foreach (string milestone in milestones)
        {
            int match = output.IndexOf(milestone, position, StringComparison.Ordinal);
            Assert.True(match >= 0, $"Missing milestone '{milestone}' after offset {position}.{Environment.NewLine}{output}");
            position = match + milestone.Length;
        }
        Assert.DoesNotContain("Goodbye.", output);
    }

    [Theory]
    [InlineData("GO UP")]
    [InlineData("GO EAST")]
    [InlineData("DROP MICROPHONE")]
    [InlineData("TAKE BRASS TOKEN")]
    [InlineData("INVENTORY")]
    [InlineData("LOOK")]
    public void DarknessInterruptsEveryWellFormedAttemptBeforeItsEffect(string action)
    {
        string output = Play("GO EAST", "GO NORTH", "FLY NORTH", "LOOK extra",
            "USE ON GOBLIN", "USE LAMP ON", "USE LAMP ON GOBLIN ON TROLL", action, "QUIT");

        Assert.Contains("It is too dark to see.", output);
        Assert.Contains("Unknown command.", output);
        Assert.Equal(4, output.Split("Invalid arguments.", StringSplitOptions.None).Length - 1);
        Assert.Contains("grue", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("You take the Brass Token", output);
        Assert.DoesNotContain("Unknown direction", output);
        Assert.DoesNotContain("no exit", output);
        Assert.DoesNotContain("You are not carrying", output);
        Assert.DoesNotContain("Goodbye.", output);
        Assert.DoesNotContain("Dust coats", output);
    }

    [Theory]
    [InlineData("TAKE LAMP")]
    [InlineData("USE LAMP")]
    public void DroppedUnlitLampCannotBeRecoveredInDarkness(string action)
    {
        string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "OPEN WOODEN DOOR",
            "GO WEST", "TAKE SPARE LAMP", "USE SPARE LAMP", "GO EAST", "USE LAMP",
            "DROP LAMP", "GO WEST", "DROP SPARE LAMP", "GO EAST", action, "QUIT");

        Assert.Contains("You drop the Lamp.", output);
        Assert.Contains("You drop the Spare Lamp.", output);
        Assert.Contains("It is too dark to see.", output);
        Assert.Contains("You are defeated.", output);
        Assert.DoesNotContain("You are not carrying LAMP.", output);
        Assert.DoesNotContain("Goodbye.", output);
        Assert.Equal(1, output.Split("You take the Lamp.", StringSplitOptions.None).Length - 1);
    }

    [Fact]
    public void DroppedLitLampStaysOnAndSafeRetreatUsesActualEntry()
    {
        string output = Play("GO EAST", "GO NORTH", "GO SOUTH", "TAKE LAMP", "GO NORTH",
            "USE LAMP", "LOOK", "USE LAMP", "USE LAMP", "DROP LAMP", "LOOK", "USE LAMP",
            "TAKE LAMP", "LOOK", "DROP LAMP", "GO SOUTH", "LOOK", "GO NORTH", "LOOK", "QUIT");
        Assert.Contains("You turn the Lamp on.", output);
        Assert.Contains("You turn the Lamp off.", output);
        Assert.Contains("Items: Brass Token, Iron Key, Lamp", output);
        Assert.Contains("You are not carrying LAMP.", output);
        Assert.Contains("Goodbye.", output);
        Assert.DoesNotContain("Grue", output);
    }

    [Fact]
    public void AvailableExitOtherThanTheEntryRouteDoesNotAvoidTheGrue()
    {
        string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH",
            "OPEN WOODEN DOOR", "USE LAMP", "GO WEST");
        Assert.Contains("grue", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Alcove", output);
    }

    [Fact]
    public void ASecondGoblinAttackEndsTheGame()
    {
        string output = Play([..ToStorage, "INTERACT LEVER", "GO NORTH", "GO EAST", "GO EAST", "QUIT"]);
        Assert.Contains("wounds you", output);
        Assert.Contains("strikes again. You are defeated.", output);
        Assert.DoesNotContain("Inner Hall", output);
        Assert.DoesNotContain("Goodbye.", output);
    }

    [Fact]
    public void ChangesPersistOnReturnVisits()
    {
        string output = Play([..ToStorage, "TAKE WEAPON", "GO WEST", "TAKE OLD COIN", "DROP OLD COIN",
            "GO EAST", "INTERACT LEVER", "GO NORTH", "USE WEAPON ON GOBLIN", "GO EAST", "GO WEST",
            "LOOK", "GO SOUTH", "GO WEST", "TAKE OLD COIN", "LOOK", "GO EAST", "GO NORTH", "GO EAST"]);
        Assert.Equal(2, output.Split("You take the Old Coin.", StringSplitOptions.None).Length - 1);
        Assert.Equal(2, output.Split("Inner Hall", StringSplitOptions.None).Length - 1);
        Assert.Contains("Iron Door (open)", output);
    }

    [Fact]
    public void LookalikeKeysFailAndTheExactTreasureIsReleasedOnce()
    {
        Room room = new("Hall", "A hall.");
        Player player = new(room);
        Item key = new("Key", "Compatible key.");
        Item lookalike = new("Key", "Incompatible key.");
        Item treasure = new("Treasure", "Objective.");
        TreasureChest chest = new("Treasure Chest", key, treasure, room);
        room.PlaceItem(lookalike);
        player.Take("KEY");
        Assert.Contains("locked", chest.Open(player));
        Assert.Null(room.FindItem("Treasure"));

        room.PlaceItem(key);
        player.Take("KEY");
        chest.Open(player);
        Assert.Same(treasure, room.FindItem("Treasure"));
        Assert.Contains("already open", chest.Open(player));
        player.Take("TREASURE");
        Assert.Null(room.FindItem("Treasure"));
        Assert.Equal(new[] { lookalike, key, treasure }, player.Inventory);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void QuitIsSafeWithOrWithoutLight(bool inDarkness)
    {
        string output = inDarkness ? Play("GO EAST", "GO NORTH", "QUIT") : Play("QUIT");
        Assert.Contains("Goodbye.", output);
        Assert.DoesNotContain("Grue", output);
    }
}
