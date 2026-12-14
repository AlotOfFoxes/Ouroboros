using System.Collections.Generic;
using UnityEngine;

public class Tiles
{
    public TileTypes tileType;
    public List<item> items;

    public Tiles()
    {
        this.items = new List<item>();
    }
}

public enum TileTypes
{
    Ground,
    Wall,
    Stairs

}