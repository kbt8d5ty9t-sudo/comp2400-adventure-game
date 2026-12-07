namespace AdventureGame;

internal sealed class Lamp(string name = "Lamp") : Item(name, "A portable lamp with a small switch.")
{
    public bool IsOn { get; private set; }

    public override string Use(Player player, string? target)
    {
        if (target is not null)
            return $"The {Name} does not take a target.";
        IsOn = !IsOn;
        return IsOn ? $"You turn the {Name} on." : $"You turn the {Name} off.";
    }
}
