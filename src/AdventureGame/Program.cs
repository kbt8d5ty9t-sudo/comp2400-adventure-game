namespace AdventureGame;

internal static class Program
{
    private static void Main() => Run(Console.In, Console.Out);

    internal static void Run(TextReader input, TextWriter output)
    {
        (Player player, Item treasure) = World.Create();
        ICommand[] commands =
        [
            new GoCommand(), new LookCommand(), new TakeCommand(), new DropCommand(),
            new UseCommand(), new OpenCommand(), new InteractCommand(), new InventoryCommand(), new QuitCommand()
        ];
        var byVerb = commands.ToDictionary(command => command.Verb, StringComparer.OrdinalIgnoreCase);

        output.WriteLine("Adventure Game");
        output.WriteLine($"Commands: {string.Join(", ", commands.Select(command => command.Syntax))}");
        output.WriteLine(player.Describe());

        while (true)
        {
            output.Write("> ");
            string? line = input.ReadLine();
            if (line is null)
                return;

            string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0 || !byVerb.TryGetValue(words[0], out ICommand? command))
            {
                output.WriteLine("Unknown command.");
                continue;
            }

            if (!command.TryParse(words[1..], out Arguments arguments))
            {
                output.WriteLine($"Invalid arguments. Usage: {command.Syntax}");
                continue;
            }

            if (!player.HasLight && !command.IsSafeInDarkness(player, arguments))
            {
                output.WriteLine(command.Interrupted(arguments));
                player.Defeat();
            }
            else
            {
                output.WriteLine(command.Execute(player, arguments));
            }
            if (command is QuitCommand || player.Health == Health.Defeated)
                return;

            if (player.Inventory.Contains(treasure))
            {
                output.WriteLine("Victory! You recovered the Treasure.");
                return;
            }
        }
    }
}
