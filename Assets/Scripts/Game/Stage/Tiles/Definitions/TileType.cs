namespace ChronowalkGame.Game.Stage.Tiles.Definitions
{
    public enum TileType
    {
        Corridor = 0,
        Wall = 1,
        Trap = 2,
        Conveyor = 3,
        // Preserve serialized enum values after removing Door from the tile layer.
        Interactable = 5,
        Exit = 6
    }
}