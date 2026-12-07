namespace AdventureGame;

internal sealed class Lamp() : Item("Lamp", "A portable lamp with a small switch.")
{
    public bool IsOn { get; private set; }

    public override string Use(Player player, string? target)
    {
        if (target is not null)
            return "The Lamp does not take a target.";
        IsOn = !IsOn;
        return IsOn ? "You turn the Lamp on." : "You turn the Lamp off.";
    }
}
