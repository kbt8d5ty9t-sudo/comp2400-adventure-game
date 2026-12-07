namespace AdventureGame;

internal static class World
{
    public static Player Create()
    {
        Room entrance = new("Entrance", "Daylight spills across the stone floor.");
        Room gallery = new("Gallery", "Faded banners hang along the walls.");
        Room archive = new("Archive", "Dust coats the shelves of old chronicles.", isLit: false);

        entrance.Connect(Direction.East, gallery);
        gallery.Connect(Direction.North, archive);
        gallery.PlaceItem(new Item("Old Coin", "A tarnished coin with a faded crest."));
        gallery.PlaceItem(new Item("Copper Ring", "A dull copper ring."));
        gallery.PlaceItem(new Lamp());
        archive.PlaceItem(new Item("Brass Token", "A square token stamped with a tower."));
        Room storage = new("Storage", "Wooden crates are stacked along the walls.");
        Room alcove = new("Alcove", "A sliver of daylight falls through a crack in the ceiling.");
        Item ironKey = new("Iron Key", "A cold iron key with a square bow.");
        gallery.Connect(Direction.East, storage);
        gallery.AttachDoor(Direction.East, new Door("Iron Door", ironKey));
        archive.PlaceItem(ironKey);

        archive.Connect(Direction.West, alcove);
        archive.AttachDoor(Direction.West, new Door("Wooden Door"));
        Room workshop = new("Workshop", "Tools and benches line the walls.");
        storage.PlaceLever(new Lever("Lever", storage, Direction.North, workshop));
        Room innerHall = new("Inner Hall", "A quiet hall stretches behind the workshop.");
        workshop.Connect(Direction.East, innerHall);
        workshop.PlaceGoblin(new Goblin("Goblin", Direction.East));
        storage.PlaceItem(new Weapon());
        workshop.PlaceItem(new Potion());
        return new Player(entrance);
    }
}
