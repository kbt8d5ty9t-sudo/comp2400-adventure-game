namespace AdventureGame;

internal sealed class Goblin(string name, Direction guardedExit)
{
    public string Name { get; } = name;
    public Direction GuardedExit { get; } = guardedExit;

    public string Block(Player player)
    {
        player.SufferAttack();
        return player.Health == Health.Defeated
            ? $"The {Name} strikes again. You are defeated."
            : $"The {Name} blocks the exit and wounds you.";
    }
}
