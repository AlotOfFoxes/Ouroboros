using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class Map
{
    
    public Tiles[,] tiles;
    public List<Area> rooms;

    public Vector3Int playerSpawn;
    public Map(Tiles[,] tilemap, List<Area> rooms, Vector3Int playerSpawn)
    {
        this.tiles = tilemap;
        this.rooms = rooms;
        this.playerSpawn = playerSpawn;
    }
    public bool IsPassable(Vector3Int position)
    {
        return TileDatabase.tileData[tiles[position.x , position.y ].tileType].isPassable;
    }

    public AmountOfItem HasItem(Vector3Int position)
    {
        if(tiles[position.x , position.y].items.Count == 1)
        {
            return AmountOfItem.Single;
        }
        if(tiles[position.x , position.y].items.Count >= 2)
        {
            return AmountOfItem.Multiple;
        }
        else
        {
            return AmountOfItem.None;
        }
    }

    public enum AmountOfItem
    {
        Single,
        Multiple,
        None
    }

    public item TakeItem(Vector3Int position, int index)
    {
        item selectedItem = tiles[position.x, position.y].items[index];
        RemoveItem(position , index);
        return selectedItem;
    }
    public void PutItem(Vector3Int position, item selectedItem)
    {
        tiles[position.x, position.y].items.Add(selectedItem);
    }

    public void RemoveItem(Vector3Int position, int index)
    {
        tiles[position.x, position.y].items.RemoveAt(index);
    }

    public List<item> ListItems(Vector3Int position)
    {
        return tiles[position.x, position.y].items;
    }

    public TileTypes ThisTileType(Vector3Int position)
    {
        
        return tiles[position.x, position.y].tileType;
    }
}