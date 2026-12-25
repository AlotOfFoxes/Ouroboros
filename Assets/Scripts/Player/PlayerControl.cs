using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System;


public class PlayerControl : MonoBehaviour
{
    public Tilemap tilemap;
    public TurnManager turnManager;
    public MessageLogManager log;
    public ItemMenu Menu { get; private set; }
    public Map CurrentMap { get; private set; }
    //public Action action;
    public Player Player { get; private set; }
    public Action Action { get; private set; }
    public bool isInUI { get; set; } = false;
    public BoxUi boxUi;
    public WorldData worldData;

    void Update()
    {
        if (ListenForInput() == ActionState.Done)
        {
            UpdatePlayerPosition();
            turnManager.EndTurn();
        }

    }

    /// <summary>
    /// Chooses between inventory or normal input, depending if the player is in ui.
    /// </summary>
    /// <returns>ActionState</returns>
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
                switch (Action.TryAction(intent))
                {
                    case ActionState.Done: return ActionState.Done;
                    case ActionState.Failed: return ActionState.Failed;
                    case ActionState.NeedInput:
                        switch (intent.action)
                        {
                            case IntentType.Grab:
                                isInUI = true;
                                Menu.GrabMenu(CurrentMap.ListItems(Player.gridPosition));
                                return ActionState.Failed;

                            case IntentType.OpenInventory:
                                isInUI = true;
                                Menu.InventoryMenu(Player.inventory);
                                return ActionState.Failed;

                            case IntentType.Drop:
                                isInUI = true;
                                Menu.DropMenu(Player.inventory);
                                return ActionState.Failed;

                            case IntentType.EquipWeapon:
                                isInUI = true;
                                Menu.EquipWeaponMenu(Player.inventory);
                                return ActionState.Failed; 
                                 
                            case IntentType.EquipArmor:
                                isInUI = true;
                                Menu.EquipArmorMenu(Player.inventory);
                                return ActionState.Failed;     
                            default:
                                return ActionState.Failed;
                        }
                    default: return ActionState.Failed;
                }
            }
            else return ActionState.Failed;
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
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            List<int> selectedItem = Menu.receiveInput("CONFIRM"); //TODO this needs to receive an item or item list and work with it. only drop and grab works with only index variable. 
            switch (Menu.MenuMode())
            {
                case ItemMenu.Mode.Grab:
                    if (selectedItem.Count != 0)
                    {
                        foreach (int index in selectedItem)
                        {
                            item item = CurrentMap.TakeItem(Player.gridPosition, index);
                            Player.inventory.Add(item);
                            CloseUI();
                        }
                        return ActionState.Done;
                    }
                    else if (selectedItem.Count == 0)
                    {
                        CloseUI();
                        return ActionState.Failed;
                    }
                    return ActionState.Failed;                      

                case ItemMenu.Mode.Inventory:
                    return ActionState.Failed;

                case ItemMenu.Mode.Drop:
                    if (selectedItem.Count != 0)
                    {
                        foreach (int index in selectedItem)
                        {
                            item _item = Player.inventory[index];
                            CurrentMap.PutItem(Player.gridPosition, _item);
                            Player.inventory.RemoveAt(index);
                            CloseUI();
                        }
                        return ActionState.Done;
                    }
                    else if (selectedItem.Count == 0)
                    {
                        CloseUI();
                        return ActionState.Failed;
                    }
                    return ActionState.Failed;

                /*case ItemMenu.Mode.EquipArmor:
                    if (selectedItem[0] != null) //ITS A FUCKING INT ASAHAHASHDJKASDF doesn't give back an item object. 
                    {
                        
                    }*/
            }
            
        }

        return ActionState.Failed;
    }
    public void UpdatePlayerPosition()
    {
        transform.position = tilemap.GetCellCenterWorld(Player.gridPosition);
        CurrentMap = worldData.floors[Player.depth];
    }
    public void InitializePlayer(Player player, Action action, ItemMenu menu, WorldData worldData)
    {
        Player = player;
        Action = action;
        CurrentMap = worldData.floors[player.depth];
        Menu = menu;
        this.worldData = worldData;
        player.gridPosition = CurrentMap.playerSpawn;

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

