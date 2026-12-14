using System.Numerics;
using Unity.GraphToolkit.Editor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CorridorGenerator
{
    public BSPnodes rootNode;
    public Tiles[,] dungeonGrid;

    public CorridorGenerator(BSPnodes node , Tiles[,] dungeonGrid)
    {
        this.rootNode = node;
        this.dungeonGrid = dungeonGrid;

    }
      public void GenerateCorridors(BSPnodes node)
    {
        if (node.IsLeaf())
        {
            return;
        }
         GenerateCorridors(node.childrenLeft);
         GenerateCorridors(node.childrenRight);

         Area LeftRoom = GetRandomRoom(node.childrenLeft);
         Area RightRoom = GetRandomRoom(node.childrenRight);

        ConnectRooms(LeftRoom, RightRoom);
        
    }
    
    public void ConnectRooms(Area LeftRoom, Area RightRoom)
    {
        Vector3Int start = (LeftRoom.startPosition + LeftRoom.endPosition) / 2;
        Vector3Int end = (RightRoom.startPosition + RightRoom.endPosition) / 2;

        //Horizontal Corridor
        for(int x = start.x ; x != end.x; x += x < end.x ? 1 : -1)
        {
            dungeonGrid[x , start.y].tileType = TileTypes.Ground;
        }
        //Vertical corridor
        for(int y = start.y ; y != end.y; y += y < end.y ? 1 : -1)
        {
            dungeonGrid[start.x , y].tileType = TileTypes.Ground;
        }
    }     

    public Area GetRandomRoom(BSPnodes node)
    {
        if (node.IsLeaf())
        {
            return node.room;
        }
        if (node.childrenLeft.IsLeaf() && node.childrenRight.IsLeaf())
        {
            if (Random.Range(1,3) == 2)
            {
                return node.childrenLeft.room;
            }
            else
            {
                return node.childrenRight.room;
            }
        }
        if (node.childrenLeft.IsLeaf() && !node.childrenRight.IsLeaf())
        {
            
            if (Random.Range(1,3) == 2)
            {
                return node.childrenLeft.room;
            }
            else
            {
                return GetRandomRoom(node.childrenRight);
            }
        }
        if (node.childrenRight.IsLeaf() && !node.childrenLeft.IsLeaf())
        {
            
            if (Random.Range(1,3) == 2)
            {
                return node.childrenRight.room;
            }
            else
            {
                return GetRandomRoom(node.childrenLeft);
            }
        }
        else
        {
            if (Random.Range(1,3) == 2)
            {
                return GetRandomRoom(node.childrenLeft);
            }
            else
            {
                return GetRandomRoom(node.childrenRight);
            }
        }
    }   
    
}




