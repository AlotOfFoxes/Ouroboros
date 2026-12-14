using System.Collections.Generic;



public static class TileDatabase
{
     
    public static Dictionary<TileTypes, TileData> tileData = new Dictionary<TileTypes, TileData>()
    {
        {TileTypes.Ground, new TileData
            {
                isPassable = true,
                blockVision = false
            }
        }
        
    ,

        {TileTypes.Wall, new TileData
            {
                isPassable = false,
                blockVision = true
            }
        }
    ,

        {TileTypes.Stairs, new TileData
            {
                isPassable = true,
                blockVision = false
            }
        }
    };
}

