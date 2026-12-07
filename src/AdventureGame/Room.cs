namespace AdventureGame;

internal enum Direction { North, South, East, West }

internal static class Directions
{
    public static Direction? Parse(string name) => name.ToUpperInvariant() switch
    {
        "NORTH" => Direction.North,
        "SOUTH" => Direction.South,
        "EAST" => Direction.East,
        "WEST" => Direction.West,
        _ => null
    };

    public static Direction Opposite(this Direction direction) => direction switch
    {
        Direction.North => Direction.South,
        Direction.South => Direction.North,
        Direction.East => Direction.West,
        Direction.West => Direction.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}

internal sealed class Room(string name, string description, bool isLit = true)
{
    private readonly Dictionary<Direction, Room> exits = new();

    private readonly Dictionary<Direction, Door> doors = new();

    public IEnumerable<Door> Doors => doors.Values;
    public Door? GetDoor(Direction direction) => doors.GetValueOrDefault(direction);
    public TreasureChest? Chest { get; private set; }

    public void PlaceChest(TreasureChest chest)
    {
        if (Chest is not null)
            throw new InvalidOperationException("This room already has a chest.");
        Chest = chest;
    }

    public IOpenable? FindOpenable(string name)
    {
        if (Chest is not null && Chest.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            return Chest;
        return Doors.FirstOrDefault(door => door.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void AttachDoor(Direction direction, Door door)
    {
        Room? destination = Destination(direction);
        Direction reverse = direction.Opposite();
        if (destination is null || doors.ContainsKey(direction) || destination.doors.ContainsKey(reverse))
            throw new InvalidOperationException("A door needs an existing passage without a door.");

        doors.Add(direction, door);
        destination.doors.Add(reverse, door);
    }

    private readonly List<Goblin> goblins = new();
    public IReadOnlyList<Goblin> Goblins => goblins.AsReadOnly();

    public void PlaceGoblin(Goblin goblin)
    {
        if (Destination(goblin.GuardedExit) is null || Guard(goblin.GuardedExit) is not null)
            throw new InvalidOperationException("A goblin needs an existing unguarded exit.");
        goblins.Add(goblin);
    }

    public bool RemoveGoblin(string name)
    {
        Goblin? goblin = goblins.Find(candidate => candidate.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return goblin is not null && goblins.Remove(goblin);
    }

    public Goblin? Guard(Direction direction) => goblins.Find(goblin => goblin.GuardedExit == direction);

    private readonly List<Item> items = new();

    public IReadOnlyList<Item> Items => items.AsReadOnly();

    public void PlaceItem(Item item)
    {
        if (items.Contains(item))
            throw new InvalidOperationException("The item is already here.");
        items.Add(item);
    }

    public Item? FindItem(string name) => items.Find(item =>
        item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public bool RemoveItem(Item item) => items.Remove(item);

    private readonly List<IInteractable> interactables = new();
    public IReadOnlyList<IInteractable> Interactables => interactables.AsReadOnly();

    public void PlaceInteractable(IInteractable interactable)
    {
        ArgumentNullException.ThrowIfNull(interactable);
        if (string.IsNullOrWhiteSpace(interactable.Name) || FindInteractable(interactable.Name) is not null)
            throw new InvalidOperationException("An interactive object needs a unique name in its room.");

        interactables.Add(interactable);
    }

    public IInteractable? FindInteractable(string name) => interactables.Find(target =>
        target.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public bool IsLit { get; } = isLit;
    public string Name { get; } = name;
    public string Description { get; } = description;
    public IEnumerable<Direction> Exits => exits.Keys;

    public Room? Destination(Direction direction) => exits.GetValueOrDefault(direction);

    public void Connect(Direction direction, Room destination)
    {
        Direction reverse = direction.Opposite();
        if (ReferenceEquals(this, destination) || exits.ContainsKey(direction)
            || destination.exits.ContainsKey(reverse))
            throw new InvalidOperationException("Both ends of a passage must be free.");

        exits.Add(direction, destination);
        destination.exits.Add(reverse, this);
    }
}
