using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;


public class PlayerControl : MonoBehaviour
{
    public Tilemap tilemap;
    public TurnManager turnManager;
    public MessageLogManager log;
    public ItemMenu Menu {get; private set;}
    public Map CurrentMap { get; private set; }
    //public Action action;
    public Player Player { get; private set; }
    public Action Action { get; private set; }
    public bool isInUI { get; set; } = false;
    public BoxUi boxUi;

    void Update()
    {
        if (ListenForInput() == ActionState.Done)
        {
            UpdatePlayerPosition();
            turnManager.EndTurn();
        }

    }

    public ActionState ListenForInput()
    {
        if (isInUI) return HandleInventoryInput();
        else return HandleNormalInput();
    }

    public ActionState HandleNormalInput()
    {
        CheckForSpecialKeys();
        foreach (char c in Input.inputString)
        {
            if (KeyBindings.keybindings.TryGetValue(c, out Intent intent))
            {
                if (intent.action == IntentType.OpenInventory) //Have to remove and replace with the NeedInput line of the tree. For testing TODO
                {
                    OpenUI(); //Needs actual fonction for Inventory. For now only open UI for testing TODO
                }
                else
                    if (Action.TryAction(intent) == ActionState.NeedInput)
                    {
                        switch (intent.action)
                        {
                            case IntentType.Grab:
                                Debug.Log(CurrentMap.ListItems(Player.gridPosition));
                                Menu.GrabMenu(CurrentMap.ListItems(Player.gridPosition));
                                break;
                            default:
                                break;


                        }
                    }



                    else
                        {
                            return ActionState.Done;
                        }




                    }
            }
            return ActionState.Failed;
        }


    public ActionState HandleInventoryInput()   //Will need to work on it more. For now the IsInUI blocks normal input, so act as a quit key TODO
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
            return ActionState.Failed;
        }
        return ActionState.Failed;
    }
    public void UpdatePlayerPosition()
    {
        transform.position = tilemap.GetCellCenterWorld(Player.gridPosition);
    }
    public void InitializePlayer(Vector3Int SpawnPoint, Player player, Action action, Map map, ItemMenu menu)
    {
        Player = player;
        Action = action;
        CurrentMap = map;
        Menu = menu; 
        player.gridPosition = SpawnPoint;
        UpdatePlayerPosition();
    }

    public bool OpenUI()
    {
        boxUi.Open();
        isInUI = true;
        return false;
    }

    public bool CloseUI()
    {
        boxUi.Close();
        isInUI = false;
        return false;
    }

    private bool CheckForSpecialKeys()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            return false;
        }
        return false;
    }
}

