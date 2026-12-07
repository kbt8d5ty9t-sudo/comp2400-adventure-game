namespace AdventureGame;

internal static class Program
{
    private static void Main()
    {
        Player player = World.Create();
        Console.WriteLine("Adventure Game");
        Console.WriteLine("Commands: GO <direction>, LOOK, TAKE <item>, DROP <item>, INVENTORY, QUIT");
        Console.WriteLine(player.Describe());
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            string[] words = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string verb = words.FirstOrDefault()?.ToUpperInvariant() ?? "";
            if (!player.HasLight)
            {
                bool attemptedAction = verb switch
                {
                    "LOOK" or "INVENTORY" => words.Length == 1,
                    "TAKE" or "DROP" => words.Length >= 2,
                    "GO" => words.Length == 2 && (Directions.Parse(words[1]) is not Direction retreat || retreat != player.ReturnDirection),
                    _ => false
                };
                if (attemptedAction)
                {
                    Console.WriteLine("A Grue finds you in the darkness. You are defeated.");
                    return;
                }
            }

            switch (verb)
            {
                case "QUIT" when words.Length == 1:
                    Console.WriteLine("Goodbye.");
                    return;
                case "LOOK" when words.Length == 1:
                    Console.WriteLine(player.Describe());
                    break;
                case "GO" when words.Length == 2:
                    Console.WriteLine(Directions.Parse(words[1]) is Direction direction
                        ? player.Move(direction) : "Unknown direction.");
                    break;
                case "TAKE" when words.Length >= 2:
                    Console.WriteLine(player.Take(string.Join(" ", words[1..])));
                    break;
                case "DROP" when words.Length >= 2:
                    Console.WriteLine(player.Drop(string.Join(" ", words[1..])));
                    break;
                case "INVENTORY" when words.Length == 1:
                    Console.WriteLine(player.DescribeInventory());
                    break;
                default:
                    Console.WriteLine("Unknown command or invalid arguments.");
                    break;
            }
        }
    }
}
