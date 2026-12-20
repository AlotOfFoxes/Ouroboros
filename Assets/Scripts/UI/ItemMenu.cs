
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ItemMenu
{
    public BoxUi boxui;
    int playerIndex;
    string _body = null;
    public List<item> itemToDisplay;
    public List<int> selectedItem;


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
        boxui.Open();
        refreshGrabMenu(playerIndex);
        return ActionState.Failed;
    }
    public ActionState GrabMenu(List<item> itemOnGround) //needs to seperate into a menu that show data and takes input and put the actual action in the action logic. Needs a class basically. AGAIN.
    {
        playerIndex = 0;
        boxui.body.text = "";
        selectedItem = new List<int>();
        boxui.header.text = "Grab what?";
        itemToDisplay = itemOnGround;
        boxui.Open();
        refreshGrabMenu(playerIndex);
        return ActionState.Failed;
    }

    private void refreshGrabMenu(int playerIndex) //Need to reformate so usable in mutilple instances. Or overload. 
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
                Debug.Log($"{playerIndex} 1 option");
                refreshGrabMenu(playerIndex);
                return null;
            }
            else
            {
                playerIndex -= 1;
                Debug.Log($"{playerIndex} 2 option");
                refreshGrabMenu(playerIndex);
                return null;
            }
        }
        if (intent == "DOWN")
        {
            if (playerIndex == itemToDisplay.Count -1)
            {
                Debug.Log($"{playerIndex} 3 option");
                refreshGrabMenu(playerIndex);
                return null;
            }
            else
            {
                playerIndex += 1;
                Debug.Log($"{playerIndex} 4 option");
                refreshGrabMenu(playerIndex);
                return null;
            }
        }
        if (intent == "SELECT")
        {
            if (IsItemAlreadyAdded(playerIndex))
            {
                Debug.Log("This item is already selected");
                refreshGrabMenu(playerIndex);
                return null;
            }
            else
            {
                selectedItem.Add(playerIndex);
                refreshGrabMenu(playerIndex);
                return null;
            }
        }
        if (intent == "UNSELECT")
        {
            selectedItem.Remove(playerIndex);
            refreshGrabMenu(playerIndex);
            return null;
        }
        if (intent == "CONFIRM")
        {
            GiveSelectedItem();
            Debug.Log("You've added item to your inventory");
            refreshGrabMenu(playerIndex);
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
        return selectedItem;
    }
}