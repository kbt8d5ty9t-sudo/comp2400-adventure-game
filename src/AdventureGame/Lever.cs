namespace AdventureGame;

internal sealed class Lever(string name, Room origin, Direction direction, Room destination) : IInteractable
{
    public string Name { get; } = name;
    public bool IsActivated => ReferenceEquals(origin.Destination(direction), destination);

    public string Status => IsActivated ? "activated" : "inactive";

    public string Interact()
    {
        if (IsActivated)
            return $"The {Name} is already activated.";
        if (origin.Destination(direction) is not null || destination.Destination(direction.Opposite()) is not null)
            return $"The {Name} cannot move; the passage is obstructed.";

        origin.Connect(direction, destination);
        return $"You pull the {Name}. A passage opens {direction.ToString().ToLowerInvariant()}.";
    }
}
