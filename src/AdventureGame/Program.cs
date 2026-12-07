namespace AdventureGame;

internal static class Program
{
    private static void Main()
    {
        Player player = World.Create();
        Console.WriteLine("Adventure Game");
        Console.WriteLine("Commands: GO <direction>, LOOK, QUIT");
        Console.WriteLine(player.Describe());
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            string[] words = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string verb = words.FirstOrDefault()?.ToUpperInvariant() ?? "";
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
                default:
                    Console.WriteLine("Unknown command or invalid arguments.");
                    break;
            }
        }
    }
}
