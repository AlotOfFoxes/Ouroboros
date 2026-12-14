using UnityEngine;
using UnityEngine.Tilemaps;

public class ItemRenderer : MonoBehaviour
{
    public Tilemap tilemap;
    public ItemSpriteDatabase itemSpriteDatabase;
    public void RenderItem(Map dungeonGrid)
    {
        tilemap.ClearAllTiles();
        for (int x = 0; x < dungeonGrid.tiles.GetLength(0); x++)
        {
            for (int y = 0; y < dungeonGrid.tiles.GetLength(1); y++)
            {
                
                Vector3Int cellPosition = new Vector3Int(x, y, 0);
                if (dungeonGrid.tiles[x, y].items.Count > 0)
                {
                    int mostRecentItemLocation = dungeonGrid.tiles[x, y].items.Count - 1;
                    tilemap.SetTile(cellPosition, itemSpriteDatabase.lookup[dungeonGrid.tiles[x, y].items[mostRecentItemLocation].itemType]);
                }
            }
        }
    }
}