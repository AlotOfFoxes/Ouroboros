using System.Collections.Generic;
using UnityEngine;



public class RoomGeneration
{
    private Tiles[,] dungeonGrid;
    public List<Area> rooms = new List<Area>();

    public RoomGeneration(Tiles[,] dungeonGrid)
    {
        this.dungeonGrid = dungeonGrid;
    }

    public void GenerateRooms(BSPnodes node)
    {
        
        if (node.IsLeaf())
        {
            int marginStartX = Random.Range(3 , 5);//UnityEngine.Random.Range(1 ,2);
            int marginEndX = Random.Range(3 , 5);//UnityEngine.Random.Range(1 ,2);
            int marginStartY = Random.Range(3 , 5);//UnityEngine.Random.Range(1 ,2);
            int marginEndY = Random.Range(3 , 5);//UnityEngine.Random.Range(1 ,2);

            Vector3Int roomStart = new Vector3Int(node.area.startPosition.x + marginStartX, node.area.startPosition.y + marginStartY, 0);
            Vector3Int roomEnd = new Vector3Int(node.area.endPosition.x - marginEndX, node.area.endPosition.y - marginEndY, 0);
            Area room = new Area(roomStart, roomEnd);
            node.room = room;
            rooms.Add(room);

            for (int x = node.area.startPosition.x + marginStartX; x < node.area.endPosition.x - marginEndX; x++)
            {

                for (int y = node.area.startPosition.y + marginStartY; y < node.area.endPosition.y - marginEndY; y++)
                {

                    dungeonGrid[x, y] = new Tiles();
                    dungeonGrid[x, y].tileType = TileTypes.Ground;
                    
                }
            }
        }
        else
        {
            GenerateRooms(node.childrenLeft);
            GenerateRooms(node.childrenRight);
        }
    }
}