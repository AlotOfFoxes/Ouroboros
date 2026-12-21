using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class ItemMenu
{
    public BoxUi boxui;
    int playerIndex;
    string _body = null;
    public List<item> itemToDisplay;
    public List<int> selectedItem;
    private Mode mode;

    //Add a enum variable which tells the class which mode it is in so that the input handler can return different methods. 


    public ItemMenu(BoxUi boxui)
    {
        this.boxui = boxui;
    }
    public ActionState InventoryMenu(List<item> inventory) //needs to seperate into a menu that show data and takes input and put the actual action in the action logic. Needs a class basically. AGAIN.
    {
        playerIndex = 0;
        boxui.body.text = "";
        selectedItem = new List<int>();
        boxui.header.text = "Inventory";
        itemToDisplay = inventory;
        mode = Mode.Inventory;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }
    public ActionState DropMenu(List<item> inventory) //needs to seperate into a menu that show data and takes input and put the actual action in the action logic. Needs a class basically. AGAIN.
    {
        playerIndex = 0;
        boxui.body.text = "";
        selectedItem = new List<int>();
        boxui.header.text = "Drop what?";
        itemToDisplay = inventory;
        mode = Mode.Drop;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }
    public ActionState GrabMenu(List<item> itemOnGround) //needs to seperate into a menu that show data and takes input and put the actual action in the action logic. Needs a class basically. AGAIN.
    {
        playerIndex = 0;
        boxui.body.text = "";
        selectedItem = new List<int>();
        boxui.header.text = "Grab what?";
        itemToDisplay = itemOnGround;
        mode = Mode.Grab;
        boxui.Open();
        refreshMenu(playerIndex);
        return ActionState.Failed;
    }

    private void refreshMenu(int playerIndex) //Need to reformate so usable in mutilple instances. Or overload. 
    {
        _body = null;
        for (int currentindex = 0; currentindex < itemToDisplay.Count; currentindex++)
        {
            if (playerIndex == currentindex && IsItemAlreadyAdded(currentindex))
            {
                _body += $">+{ItemDatabase.itemsData[itemToDisplay[playerIndex].itemType].name} \n";
            }
            else if (IsItemAlreadyAdded(currentindex))
            {
                _body += $"+{ItemDatabase.itemsData[itemToDisplay[playerIndex].itemType].name} \n";
            }
            else if (playerIndex == currentindex)
            {
                _body += $">{ItemDatabase.itemsData[itemToDisplay[playerIndex].itemType].name} \n";
            }
            else _body += $"{ItemDatabase.itemsData[itemToDisplay[playerIndex].itemType].name} \n";
            boxui.body.text = _body;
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

    public enum Mode
    {
        Inventory,
        Grab,
        Drop
    }

}
