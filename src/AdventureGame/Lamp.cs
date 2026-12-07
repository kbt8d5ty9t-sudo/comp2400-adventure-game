namespace AdventureGame;

internal sealed class Lamp() : Item("Lamp", "A portable lamp with a small switch.")
{
    public bool IsOn { get; private set; }

    public string Toggle()
    {
        IsOn = !IsOn;
        return IsOn ? "You turn the Lamp on." : "You turn the Lamp off.";
    }
}
