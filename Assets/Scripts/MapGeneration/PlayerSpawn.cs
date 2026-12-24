using System.Collections.Generic;
using UnityEngine;


public class PlayerSpawner
{
    public List<Area> rooms;
    public Tiles[,] dungeonGrid;

    public PlayerSpawner(Tiles[,] dungeonGrid , List<Area> rooms)
    {
        this.rooms= rooms;
        this.dungeonGrid = dungeonGrid;
    }

    public Vector3Int InitializeSpawn()
    {
        Vector3Int playerPosition = ChooseSpawnPoint();
        SetStairsTile(dungeonGrid , playerPosition);
        return playerPosition;
    }

    public Vector3Int ChooseSpawnPoint()
    {
        int roomNumber = Random.Range(0 , rooms.Count);
        Vector3Int startRoom  = rooms[roomNumber].startPosition;
        Vector3Int endRoom  = rooms[roomNumber].endPosition;

        int playerXPosition = Random.Range(startRoom.x , endRoom.x);
        int playerYPosition = Random.Range(startRoom.y , endRoom.y);

        Vector3Int playerPosition = new Vector3Int(playerXPosition, playerYPosition,0 );
        return playerPosition;

    }

    public void SetStairsTile(Tiles[,] dungeonGrid, Vector3Int playerPosition)
    {
        dungeonGrid[playerPosition.x , playerPosition.y].tileType = TileTypes.Stairs;
    }

    //TEST, TO REMOVE!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    public void SetDagger(Tiles[,] dungeonGrid, Vector3Int playerPosition)
    {
        item dagger = new item(ItemType.Dagger); 
        dungeonGrid[playerPosition.x , playerPosition.y].items.Add(dagger);
    }

    public void SetArmor(Tiles[,] dungeonGrid, Vector3Int playerPosition)
    {
        item leatherArmor = new item(ItemType.LeatherArmor); 
        dungeonGrid[playerPosition.x , playerPosition.y].items.Add(leatherArmor);
    }
}