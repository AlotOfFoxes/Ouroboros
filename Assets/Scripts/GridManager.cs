using System;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public DungeonGenerator dungeonGenerator;
    public MapRenderer mapRenderer;
    public ItemRenderer itemRenderer;
    public PlayerControl playerControl;
    public MessageLogManager log;
    public Player player;
    public Action action;
    public BoxUi boxUi;
    public ItemMenu itemMenu;

    Map[] floors = new Map[5];
    void Start()
    {
        player = new Player();
        dungeonGenerator = new DungeonGenerator(player.depth);
        floors[player.depth] = dungeonGenerator.GenerateDungeon();
        action = new Action(player, floors[player.depth], log);
        itemMenu = new ItemMenu(boxUi);
        playerControl.InitializePlayer(player, action, floors[player.depth], itemMenu);
        RefreshEverything();
        log.AddToLog("The air feels stale...");
    }

    public void RefreshEverything()
    {
        mapRenderer.RenderMap(floors[player.depth]);
        itemRenderer.RenderItem(floors[player.depth]);
    }
}

