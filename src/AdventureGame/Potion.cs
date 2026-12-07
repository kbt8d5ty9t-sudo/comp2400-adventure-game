namespace AdventureGame;

internal sealed class Potion() : Item("Potion", "A small vial of restorative medicine.")
{
    public override string Use(Player player, string? target) => target is null
        ? player.Drink(this) : "The Potion does not take a target.";
}
