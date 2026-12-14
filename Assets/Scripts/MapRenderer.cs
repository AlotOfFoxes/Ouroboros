using UnityEngine;
using UnityEngine.Tilemaps;

public class MapRenderer : MonoBehaviour
{
    public Tilemap tilemap;
    public TileSpriteDatabase tileSpriteDatabase;
    public void RenderMap(Map dungeonGrid)
    {
        tilemap.ClearAllTiles();
        for (int x = 0; x < dungeonGrid.tiles.GetLength(0); x++)
        {
            for (int y = 0; y < dungeonGrid.tiles.GetLength(1); y++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y, 0);
                tilemap.SetTile(cellPosition, tileSpriteDatabase.lookup[dungeonGrid.tiles[x, y].tileType]);

            }
        }
    }
}