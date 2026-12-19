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
    public BoxUi boxUi;
    public ItemMenu itemMenu;
    

    public int mapHeight = 30;
    public int mapLenght = 52;
    public int iteration = 4;
    void Start()
    {
        player = new Player();
        dungeonGenerator = new DungeonGenerator(mapLenght,mapHeight,iteration);
        dungeonMap = dungeonGenerator.GenerateDungeon();
        action = new Action(player, dungeonMap, log);
        itemMenu = new ItemMenu(boxUi);
        playerControl.InitializePlayer(dungeonMap.playerSpawn, player, action, dungeonMap, itemMenu);
        RefreshEverything();
        log.AddToLog("The air feels stale...");
    }

    public void RefreshEverything()
    {
        mapRenderer.RenderMap(dungeonMap);
        itemRenderer.RenderItem(dungeonMap);
    }
}

