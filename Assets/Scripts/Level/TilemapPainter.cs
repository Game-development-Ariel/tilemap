using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Paints the generated map on the tilemaps: floor tiles on the floor layer and wall tiles on the wall layer.
/// A wall that has floor right below it shows its front face, and every other wall shows its top, like in the real game.
/// The wall layer has the collider, so painting it also builds the walls the hero bumps into.
/// </summary>
public class TilemapPainter : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;
    [SerializeField] private GameEvent levelBuilt;

    [SerializeField] private Tilemap floorLayer;
    [SerializeField] private Tilemap wallLayer;

    [Tooltip("One of these is picked at random for every floor cell")]
    [SerializeField] private TileBase[] floorTiles;

    [Tooltip("The top of a wall, seen from above")]
    [SerializeField] private TileBase[] wallTopTiles;

    [Tooltip("The front of a wall. Used when there is floor right below the wall")]
    [SerializeField] private TileBase[] wallFaceTiles;

    [Tooltip("How many cells of solid wall are painted around the map, so the camera never shows empty space")]
    [SerializeField] private int wallAroundTheMap = 10;

    private void OnEnable()
    {
        levelBuilt.Subscribe(Paint);
    }

    private void OnDisable()
    {
        levelBuilt.Unsubscribe(Paint);
    }

    private void Paint()
    {
        TunnelMap map = level.Map;
        // The tiles are picked with the level's seed, so the same seed also looks the same.
        var random = new System.Random(level.Seed);
        floorLayer.ClearAllTiles();
        wallLayer.ClearAllTiles();

        for (int x = -wallAroundTheMap; x < map.Width + wallAroundTheMap; x++)
        {
            for (int y = -wallAroundTheMap; y < map.Height + wallAroundTheMap; y++)
            {
                var cell = new Vector2Int(x, y);
                var tilePosition = new Vector3Int(x, y, 0);
                if (map.IsFloor(cell))
                {
                    floorLayer.SetTile(tilePosition, Pick(floorTiles, random));
                }
                else
                {
                    bool floorBelow = map.IsFloor(cell + Vector2Int.down);
                    wallLayer.SetTile(tilePosition, Pick(floorBelow ? wallFaceTiles : wallTopTiles, random));
                }
            }
        }

        // The collider normally updates at the end of the frame. The guards are placed right now, so it updates now.
        if (wallLayer.TryGetComponent(out TilemapCollider2D wallCollider))
        {
            wallCollider.ProcessTilemapChanges();
        }
    }

    private static TileBase Pick(TileBase[] tiles, System.Random random)
    {
        return tiles[random.Next(tiles.Length)];
    }
}
