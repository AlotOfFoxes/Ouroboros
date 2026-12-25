using System;
using Unity.ProjectAuditor.Editor;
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
    public WorldData worldData;

    void Start()
    {
        worldData = new WorldData(dungeonGenerator);
        player = new Player();
        dungeonGenerator = new DungeonGenerator();
        worldData = new WorldData(dungeonGenerator);
        worldData.CreateFloor(player.depth);
        action = new Action(player, log, worldData);
        itemMenu = new ItemMenu(boxUi);
        playerControl.InitializePlayer(player, action, itemMenu, worldData);
        RefreshEverything();
        log.AddToLog("The air feels stale...");
    }

    public void RefreshEverything()
    {
        mapRenderer.RenderMap(worldData.floors[player.depth]);
        itemRenderer.RenderItem(worldData.floors[player.depth]);
    }
}

