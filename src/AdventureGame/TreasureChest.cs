namespace AdventureGame;

internal sealed class TreasureChest(string name, Item key, Item treasure, Room room) : IOpenable
{
    private Item? contents = treasure;

    public string Name { get; } = name;
    public bool IsOpen => contents is null;
    public string State => IsOpen ? "open" : "locked";

    public string Open(Player player)
    {
        if (contents is null)
            return $"The {Name} is already open.";
        if (!player.Inventory.Contains(key))
            return $"The {Name} is locked. You need the compatible key.";

        room.PlaceItem(contents);
        contents = null;
        return $"You open the {Name}. The Treasure is now within reach.";
    }
}
