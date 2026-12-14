using UnityEngine;

public class GridManager : MonoBehaviour
{
    public DungeonGenerator dungeonGenerator;
    public MapRenderer mapRenderer;
    public ItemRenderer itemRenderer;
    public PlayerControl playerControl;
    public Map dungeonMap;
    public MessageLogManager log;
    

    public int mapHeight = 30;
    public int mapLenght = 52;
    public int iteration = 4;
    void Start()
    {
        DungeonGenerator dungeonGenerator = new DungeonGenerator(mapLenght,mapHeight,iteration);
        dungeonMap = dungeonGenerator.GenerateDungeon();
        playerControl.getMap(dungeonMap);
        RefreshEverything();
        log.WelcomingMessage();
    }

    public void RefreshEverything()
    {
        mapRenderer.RenderMap(dungeonMap);
        itemRenderer.RenderItem(dungeonMap);
    }
    //testGIthub
}

