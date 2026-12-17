using NUnit.Framework;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerControl : MonoBehaviour
{
    public Tilemap tilemap;
    public TurnManager turnManager;
    public Map CurrentMap { get; private set; }
    public MessageLogManager log;
    //public Action action;
    public Player Player { get; private set; }
    public Action Action { get; private set; }
    public bool isInInventory { get; set; } = false;
    public BoxUi boxUi;

    void Update()
    {
        if (ListenForInput())
        {
            UpdatePlayerPosition();
            turnManager.EndTurn();
        }

    }

    public bool ListenForInput()
    {
        if (isInInventory) return HandleInventoryInput();
        else return HandleNormalInput();
    }

    public bool HandleNormalInput()
    {
        foreach (char c in Input.inputString)
        {
            if (KeyBindings.keybindings.TryGetValue(c, out Intent intent))
            {
                if (intent.action == IntentType.OpenInventory)
                {
                    OpenInventory();
                }
                else
                    return Action.TryAction(intent);
            }
        }
        return false;
    }


    public bool HandleInventoryInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.I))
        {
            CloseInventory();
            return false;
        }
        return false;
    }


    public void SetMap(Map map)
    {
        CurrentMap = map;
    }
    public void UpdatePlayerPosition()
    {
        transform.position = tilemap.GetCellCenterWorld(Player.gridPosition);
    }
    public void InitializePlayer(Map map, Player player, Action action)
    {
        CurrentMap = map;
        Player = player;
        Action = action;
        player.gridPosition = CurrentMap.playerSpawn;
        UpdatePlayerPosition();
    }

    public bool OpenInventory()
    {
        boxUi.Open();
        isInInventory = true;
        return false;
    }

    public bool CloseInventory()
    {
        boxUi.Close();
        isInInventory = false;
        return false;
    }

}

