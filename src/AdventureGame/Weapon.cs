namespace AdventureGame;

internal sealed class Weapon() : Item("Weapon", "A balanced sword.")
{
    public override string Use(Player player, string? target)
    {
        if (target is null)
            return "Choose a target with USE WEAPON ON <goblin>.";
        if (!player.Location.RemoveGoblin(target))
            return $"There is no {target} to fight here.";

        return $"You defeat the {target}.";
    }
}
