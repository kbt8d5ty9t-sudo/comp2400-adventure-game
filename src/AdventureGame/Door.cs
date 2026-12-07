namespace AdventureGame;

internal sealed class Door(string name, Item? key = null) : IOpenable
{
    public string Name { get; } = name;
    public bool IsLocked => key is not null && !IsOpen;
    public bool IsOpen { get; private set; }
    public string State => IsOpen ? "open" : IsLocked ? "locked" : "closed";

    public string Open(Player player)
    {
        if (IsOpen)
            return $"The {Name} is already open.";
        if (IsLocked && !player.Inventory.Contains(key!))
            return $"The {Name} is locked. You need the compatible key.";

        IsOpen = true;
        return $"You open the {Name}.";
    }
}
