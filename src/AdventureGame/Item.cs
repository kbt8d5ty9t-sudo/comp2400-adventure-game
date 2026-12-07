namespace AdventureGame;

internal class Item(string name, string description)
{
    public string Name { get; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("An item needs a name.", nameof(name)) : name;
    public string Description { get; } = description;

    public virtual string Use(Player player, string? target) => $"You cannot use the {Name}.";
}
