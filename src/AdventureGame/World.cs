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
        return new Player(entrance);
    }
}
