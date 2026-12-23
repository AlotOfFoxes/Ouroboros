using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



public class DungeonGenerator 
{
    public int dungeonHeight;
    public int dungeonWidth;
    private int iteration;
    private MapGenerationDatabase GenerationDatabase = new MapGenerationDatabase();

    public void GetGenData(int depth)
    {
        GenData genData = GenerationDatabase.GenDatabase[depth];
        dungeonHeight = genData.height;
        dungeonWidth = genData.length;
        iteration = genData.iteration;
    }
    
    public Map GenerateDungeon(int depth)
    {
        GetGenData(depth);
        Tiles [,] dungeonGrid = new Tiles[dungeonWidth , dungeonHeight];
        Area gridSpan = new Area(new Vector3Int(0,0,0), new Vector3Int(dungeonWidth,dungeonHeight,0));
        InitializeDungeon(dungeonGrid);
        BSPnodes rootNode = new BSPnodes(gridSpan);
        BSPGeneration bSPGeneration = new BSPGeneration();
        bSPGeneration.GenerateAreas(iteration ,rootNode);
        RoomGeneration roomGeneration = new RoomGeneration(dungeonGrid);
        roomGeneration.GenerateRooms(rootNode);
        List<Area> roomsList = roomGeneration.rooms;
        CorridorGenerator corridorGenerator = new CorridorGenerator(rootNode, dungeonGrid);
        corridorGenerator.GenerateCorridors(rootNode);
        PlayerSpawner playerspawner = new PlayerSpawner(dungeonGrid, roomsList);
        Vector3Int playerPosisiton = playerspawner.InitializeSpawn();
        Debug.Log($"the player position is{playerPosisiton}");
        playerspawner.SetDagger(dungeonGrid, playerPosisiton); //^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        playerspawner.SetDagger(dungeonGrid, playerPosisiton);
        playerspawner.SetDagger(dungeonGrid, playerPosisiton); //Test to remove after implementation|
        Map dungeonMap = new Map(dungeonGrid, roomsList, playerPosisiton);
        return dungeonMap;
    }

    private void InitializeDungeon(Tiles [,] dungeonGrid)
    {
        //fills the dungeonGrid with walls
        for (int x = 0; x < dungeonWidth; x ++)
        {       
            for (int y = 0; y < dungeonHeight; y++)
            {
                dungeonGrid[x , y] = new Tiles();
                dungeonGrid[x , y].tileType = TileTypes.Wall;  //Fills the entire play area with walls
             }
        }
    }
}





    


    