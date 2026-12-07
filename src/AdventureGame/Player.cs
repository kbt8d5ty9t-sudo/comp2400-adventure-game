namespace AdventureGame;

internal enum Health { Healthy, Wounded, Defeated }

internal sealed class Player(Room entrance)
{
    public Health Health { get; private set; } = Health.Healthy;

    public void SufferAttack() => Health = Health == Health.Healthy ? Health.Wounded : Health.Defeated;

    public void Defeat() => Health = Health.Defeated;

    private readonly List<Item> inventory = new();

    public IReadOnlyList<Item> Inventory => inventory.AsReadOnly();

    public string Take(string name)
    {
        Item? item = Location.FindItem(name);
        if (item is null)
            return $"There is no collectible {name} here.";

        Location.RemoveItem(item);
        inventory.Add(item);
        return $"You take the {item.Name}.";
    }

    public Item? FindCarried(string name) => inventory.Find(item =>
        item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public string Drop(string name)
    {
        Item? item = FindCarried(name);
        if (item is null)
            return $"You are not carrying {name}.";

        Location.PlaceItem(item);
        inventory.Remove(item);
        return $"You drop the {item.Name}.";
    }

    public string Drink(Potion potion)
    {
        if (Health != Health.Wounded)
            return "You do not need a Potion.";
        if (!inventory.Remove(potion))
            return "You are not carrying that Potion.";

        Health = Health.Healthy;
        return "You drink the Potion. You are healthy again.";
    }

    public string DescribeInventory() => $"Inventory: {ListItems(inventory)}";

    private static string ListItems(IReadOnlyList<Item> items) =>
        items.Count == 0 ? "(empty)" : string.Join(", ", items.Select(item => item.Name));

    public Room Location { get; private set; } = entrance;

    public Direction? ReturnDirection { get; private set; }
    public bool HasLight => Location.IsLit
        || inventory.OfType<Lamp>().Any(lamp => lamp.IsOn)
        || Location.Items.OfType<Lamp>().Any(lamp => lamp.IsOn);

    public string Move(Direction direction)
    {
        Room? destination = Location.Destination(direction);
        if (destination is null)
            return $"There is no exit {direction.ToString().ToLowerInvariant()}.";

        if (Location.GetDoor(direction) is Door { IsOpen: false } door)
            return $"The {door.Name} blocks the exit ({door.State}).";

        if (Location.Guard(direction) is Goblin goblin)
            return goblin.Block(this);

        Location = destination;
        ReturnDirection = direction.Opposite();
        return Describe();
    }

    public string Describe()
    {
        if (!HasLight)
            return "It is too dark to see.";

        List<string> lines =
        [
            Location.Name,
            Location.Description,
            $"Exits: {string.Join(", ", Location.Exits)}",
            $"Items: {ListItems(Location.Items)}"
        ];
        lines.AddRange(Location.Doors.Select(door => $"Door: {door.Name} ({door.State})"));
        lines.AddRange(Location.Interactables.Select(target => $"Mechanism: {target.Name} ({target.Status})"));
        lines.AddRange(Location.Goblins.Select(goblin => $"Creature: {goblin.Name} (guards {goblin.GuardedExit})"));
        if (Location.Chest is TreasureChest chest)
            lines.Add($"Container: {chest.Name} ({chest.State})");
        return string.Join(Environment.NewLine, lines);
    }
}
