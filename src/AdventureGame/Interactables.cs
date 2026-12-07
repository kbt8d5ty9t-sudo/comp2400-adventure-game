namespace AdventureGame;

internal interface IInteractable
{
    string Name { get; }
    string Status { get; }
    string Interact();
}

internal interface IOpenable
{
    string Name { get; }
    string Open(Player player);
}
