using System.Collections.Generic;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;


public class ItemMenu
{
    public BoxUi boxui;
    int playerIndex;
    string _body = null;
    string second_body = null;
    public List<item> itemToDisplay;
    public List<int> selectedItem;
    private Mode mode;
    private bool SingleChoice;


    public ItemMenu(BoxUi boxui)
    {
        this.boxui = boxui;
    }


    //All the 'X'Menu method should only be one method that takes parameters that define which job it does, but for now this works.

    public ActionState InventoryMenu(List<item> inventory) 
    {
        playerIndex = 0;
        ReintializeMenuTexts();
        selectedItem = new List<int>();
        boxui.header.text = "Inventory";
        itemToDisplay = new List<item>(inventory);
        SingleChoice = false;
        mode = Mode.Inventory;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }

    public ActionState EquipWeaponMenu(List<item> inventory) 
    {
        playerIndex = 0;
        ReintializeMenuTexts();
        selectedItem = new List<int>();
        boxui.header.text = "Wield what?";
        itemToDisplay = new List<item>(inventory);
        SingleChoice = true;
        mode = Mode.EquipWeapon;
        boxui.Open();
        refreshMenu(playerIndex);
        
        return ActionState.Failed;
    }

    public ActionState EquipArmorMenu(List<item> inventory) 
    {
        playerIndex = 0;
        ReintializeMenuTexts();
        selectedItem = new List<int>();
        boxui.header.text = "Wear what?";
        itemToDisplay = new List<item>(inventory);
        SingleChoice = true;
        mode = Mode.EquipArmor;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }
    public ActionState DropMenu(List<item> inventory) 
    {
        playerIndex = 0;
        ReintializeMenuTexts();
        selectedItem = new List<int>();
        boxui.header.text = "Drop what?";
        itemToDisplay = new List<item>(inventory);
        SingleChoice = false;
        mode = Mode.Drop;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }
    public ActionState GrabMenu(List<item> itemOnGround) 
    {
        playerIndex = 0;
        ReintializeMenuTexts();
        selectedItem = new List<int>();
        boxui.header.text = "Grab what?";
        itemToDisplay = new List<item>(itemOnGround);
        SingleChoice = false;
        mode = Mode.Grab;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }

    private void refreshMenu(int playerIndex) //Need to reformate so usable in mutilple instances. Or overload. 
    {
        switch (mode)
        {
            case Mode.EquipWeapon:
                FilterItem(ItemCategory.Weapon);
                InitializeBody();
                break;

            case Mode.EquipArmor:  
                FilterItem(ItemCategory.Armor);
                InitializeBody();
                break;

            case Mode.Drop:  
                InitializeBody();
                break;

            case Mode.Grab:  
                InitializeBody();
                break;
            
            case Mode.Inventory:  
                InitializeBody();
                break;

            default: break;
        }
    }

    private void InitializeBody()
    {
        _body = null;
        for (int currentindex = 0; currentindex < itemToDisplay.Count; currentindex++)
        {
            if (playerIndex == currentindex && IsItemAlreadyAdded(currentindex))
            {
                _body += $">+{ItemDatabase.itemsData[itemToDisplay[currentindex].itemType].name} \n";
            }
            else if (IsItemAlreadyAdded(currentindex))
            {
                _body += $"+{ItemDatabase.itemsData[itemToDisplay[currentindex].itemType].name} \n";
            }
            else if (playerIndex == currentindex)
            {
                _body += $">{ItemDatabase.itemsData[itemToDisplay[currentindex].itemType].name} \n";
            }
            else _body += $"{ItemDatabase.itemsData[itemToDisplay[currentindex].itemType].name} \n";
            boxui.body.text = _body;
            boxui.info.text = ItemDatabase.itemsData[itemToDisplay[playerIndex].itemType].description;
        }
    }

    private void InitializeSecondBody() //DOTO
    {
        _body = null;
        for (int currentindex = 0; currentindex < itemToDisplay.Count; currentindex++)
        {
            
            //need to come up with a **INTELLIGENT** way of showing what the player is equipped with.
            
        }
    }


    public List<int> receiveInput(string intent)
    {
        if (intent == "UP")
        {
            if (playerIndex == 0)
            {
                refreshMenu(playerIndex);
                return null;
            }
            else
            {
                playerIndex -= 1;
                refreshMenu(playerIndex);
                return null;
            }
        }
        if (intent == "DOWN")
        {
            if (playerIndex == itemToDisplay.Count - 1)
            {
                refreshMenu(playerIndex);
                return null;
            }
            else
            {
                playerIndex += 1;
                refreshMenu(playerIndex);
                return null;
            }
        }
        if (intent == "SELECT")
        {
            if (IsItemAlreadyAdded(playerIndex))
            {
                refreshMenu(playerIndex);
                return null;
            }
            else
            {
                if (SingleChoice)
                {
                    selectedItem.Clear();
                }
                selectedItem.Add(playerIndex);
                refreshMenu(playerIndex);
                return null;
            }
        }
        if (intent == "UNSELECT")
        {
            selectedItem.Remove(playerIndex);
            refreshMenu(playerIndex);
            return null;
        }
        if (intent == "CONFIRM")
        {
            switch (mode)
            {
                case Mode.Grab:
                    GiveSelectedItem();
                    refreshMenu(playerIndex);
                    return GiveSelectedItem();

                case Mode.Inventory:
                    return null;

                case Mode when mode == Mode.EquipArmor || mode == Mode.EquipWeapon:
                    return selectedItem; 
                    
            }



            GiveSelectedItem();
            Debug.Log("You've added item to your inventory");
            refreshMenu(playerIndex);
            return GiveSelectedItem();
        }
        return null;
    }
    private bool IsItemAlreadyAdded(int playerIndex)
    {
        foreach (int index in selectedItem)
            if (index == playerIndex)
            {
                return true;
            }
        return false;
    }

    public List<int> GiveSelectedItem()
    {
        selectedItem.Sort();
        selectedItem.Reverse();

        return selectedItem;
    }
    public Mode MenuMode()
    {
        return mode;
    }

    

    public void FilterItem(ItemCategory filter)
    {
        List<item>ItemsToRemove = new List<item>();
        foreach (item item in itemToDisplay)
        {
            if (ItemDatabase.itemsData[item.itemType].category != filter)  //Now works but seems like there's a better solution.
            {
                ItemsToRemove.Add(item);
            }
            
            else continue;
        }
        foreach (item item in ItemsToRemove)
        {
            itemToDisplay.Remove(item);
        }
        
    }
    public enum Mode
    {
        Inventory,
        Grab,
        Drop,
        EquipWeapon,
        EquipArmor
    }

    public void ReintializeMenuTexts()
    {
        boxui.header.text = null;
        boxui.body.text = null;
        boxui.second_body.text = null;
        boxui.info.text = null;
    }

}
