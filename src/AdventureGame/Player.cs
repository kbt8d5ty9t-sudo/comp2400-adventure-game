namespace AdventureGame;

internal sealed class Player(Room entrance)
{
    public Room Location { get; private set; } = entrance;

    public string Move(Direction direction)
    {
        Room? destination = Location.Destination(direction);
        if (destination is null)
            return $"There is no exit {direction.ToString().ToLowerInvariant()}.";

        Location = destination;
        return Describe();
    }

    public string Describe() =>
        $"{Location.Name}\n{Location.Description}\nExits: {string.Join(", ", Location.Exits)}";
}
