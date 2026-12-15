using UnityEngine;

public class GridManager : MonoBehaviour
{
    public DungeonGenerator dungeonGenerator;
    public MapRenderer mapRenderer;
    public ItemRenderer itemRenderer;
    public PlayerControl playerControl;
    public Map dungeonMap;
    public MessageLogManager log;
    public Player player;
    public Action action;
    

    public int mapHeight = 30;
    public int mapLenght = 52;
    public int iteration = 4;
    void Start()
    {
        player = new Player();
        playerControl.getPlayer(player);
        
        dungeonGenerator = new DungeonGenerator(mapLenght,mapHeight,iteration);
        dungeonMap = dungeonGenerator.GenerateDungeon();
        playerControl.getMap(dungeonMap);
        action = new Action(player, dungeonMap, log);
        playerControl.getAction(action);
        RefreshEverything();
        log.WelcomingMessage();
    }

    public void RefreshEverything()
    {
        mapRenderer.RenderMap(dungeonMap);
        itemRenderer.RenderItem(dungeonMap);
    }
}

