namespace AdventureGame;

internal interface ICommand
{
    string Verb { get; }
    string Syntax { get; }
    bool TryParse(string[] words, out Arguments arguments);
    bool IsSafeInDarkness(Player player, Arguments arguments);
    string Interrupted(Arguments arguments);
    string Execute(Player player, Arguments arguments);
}

internal readonly record struct Arguments(string Name, string? Target = null);

internal abstract class Command(string syntax, int minimum, int maximum = int.MaxValue) : ICommand
{
    public string Verb => Syntax.Split(' ')[0];
    public string Syntax { get; } = syntax;

    public virtual bool TryParse(string[] words, out Arguments arguments)
    {
        arguments = new(string.Join(" ", words));
        return words.Length >= minimum && words.Length <= maximum;
    }

    public virtual bool IsSafeInDarkness(Player player, Arguments arguments) => false;

    public virtual string Interrupted(Arguments arguments) =>
        "A Grue finds you in the darkness. You are defeated.";

    public abstract string Execute(Player player, Arguments arguments);
}

internal sealed class GoCommand() : Command("GO <direction>", 1, 1)
{
    public override bool IsSafeInDarkness(Player player, Arguments arguments) =>
        Directions.Parse(arguments.Name) is Direction direction && direction == player.ReturnDirection;

    public override string Interrupted(Arguments arguments) =>
        $"You feel for a way {arguments.Name}, but a Grue reaches you first. You are defeated.";

    public override string Execute(Player player, Arguments arguments) =>
        Directions.Parse(arguments.Name) is Direction direction
            ? player.Move(direction) : "Unknown direction. Try NORTH, SOUTH, EAST, or WEST.";
}

internal sealed class LookCommand() : Command("LOOK", 0, 0)
{
    public override string Execute(Player player, Arguments arguments) => player.Describe();
}

internal sealed class TakeCommand() : Command("TAKE <item>", 1)
{
    public override string Execute(Player player, Arguments arguments) => player.Take(arguments.Name);
}

internal sealed class DropCommand() : Command("DROP <item>", 1)
{
    public override string Interrupted(Arguments arguments) =>
        "You fumble in the dark. A Grue strikes before you can drop anything. You are defeated.";

    public override string Execute(Player player, Arguments arguments) => player.Drop(arguments.Name);
}

internal sealed class InventoryCommand() : Command("INVENTORY", 0, 0)
{
    public override string Interrupted(Arguments arguments) =>
        "You reach for your pack and hear a Grue breathing beside you. You are defeated.";

    public override string Execute(Player player, Arguments arguments) => player.DescribeInventory();
}

internal sealed class QuitCommand() : Command("QUIT", 0, 0)
{
    public override bool IsSafeInDarkness(Player player, Arguments arguments) => true;

    public override string Execute(Player player, Arguments arguments) => "Goodbye.";
}

internal sealed class UseCommand() : Command("USE <item> [ON <target>]", 1)
{
    public override bool TryParse(string[] words, out Arguments arguments)
    {
        arguments = default;
        int separator = Array.FindIndex(words, IsSeparator);
        if (separator < 0)
            return base.TryParse(words, out arguments);
        if (separator == 0 || separator == words.Length - 1 || words[(separator + 1)..].Any(IsSeparator))
            return false;

        arguments = new(string.Join(" ", words[..separator]), string.Join(" ", words[(separator + 1)..]));
        return true;
    }

    private static bool IsSeparator(string word) => word.Equals("ON", StringComparison.OrdinalIgnoreCase);

    public override bool IsSafeInDarkness(Player player, Arguments arguments) =>
        arguments.Target is null && player.FindCarried(arguments.Name) is Lamp { IsOn: false };

    public override string Execute(Player player, Arguments arguments) =>
        player.FindCarried(arguments.Name)?.Use(player, arguments.Target)
            ?? $"You are not carrying {arguments.Name}.";
}

internal sealed class OpenCommand() : Command("OPEN <object>", 1)
{
    public override string Execute(Player player, Arguments arguments) =>
        player.Location.FindDoor(arguments.Name) is Door door
            ? door.Open(player) : $"There is no openable {arguments.Name} here.";
}

internal sealed class InteractCommand() : Command("INTERACT <object>", 1)
{
    public override string Execute(Player player, Arguments arguments) =>
        player.Location.Lever is Lever lever && lever.Name.Equals(arguments.Name, StringComparison.OrdinalIgnoreCase)
            ? lever.Interact() : $"There is no interactable {arguments.Name} here.";
}
