using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System;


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
                    isInUI = true;
                    Menu.InventoryMenu(Player.inventory); //Needs actual fonction for Inventory. For now only open UI for testing TODO
                }
                else
                    if (Action.TryAction(intent) == ActionState.NeedInput)
                    {
                        
                        switch (intent.action)
                        {
                            case IntentType.Grab:
                                isInUI = true;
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


    public ActionState HandleInventoryInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
            return ActionState.Failed;
        }
        if (Input.GetKeyDown(KeyCode.Keypad8))                  //
            Menu.receiveInput("UP");                            // This entire block is to rework. Maybe wrap with a dictionnary.
        if (Input.GetKeyDown(KeyCode.Keypad2))                  //
            Menu.receiveInput("DOWN");
        if (Input.GetKeyDown(KeyCode.Keypad6))
            Menu.receiveInput("SELECT");
        if (Input.GetKeyDown(KeyCode.Keypad4))
            Menu.receiveInput("UNSELECT");
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)){

            List<int> selectedItem = new List<int>();
            selectedItem = Menu.receiveInput("CONFIRM");
            if(selectedItem != null)
            {
                foreach (int index in selectedItem)
                {                                                   //needs work around, only works if player select from top to bottom. 
                    item item = CurrentMap.TakeItem(Player.gridPosition, index); //if not, item gets slide to the left in the list TODO
                    Player.inventory.Add(item);
                    CloseUI();
                }
            }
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

