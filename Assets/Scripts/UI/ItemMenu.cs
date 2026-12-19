
using System.Collections.Generic;
public class ItemMenu
{
    public BoxUi boxui;

    public ItemMenu(BoxUi boxui)
    {
        this.boxui = boxui;
    }
    public ActionState GrabMenu(List<item> itemOnGround) //needs to seperate into a menu that show data and takes input and put the actual action in the action logic. Needs a class basically. AGAIN.
    {
        boxui.header.text = "Grab what?";
        //item selectedItem;
        int playerIndex = 1;
        string _body = "";
        boxui.Open();
        refreshGrabMenu(playerIndex, itemOnGround, _body);
        boxui.body.text = _body;
        
        return ActionState.Done;
    }

    private void refreshGrabMenu(int playerIndex, List<item> itemOnGround, string _body) //List doesn't appear. TODO
    {
        _body = "";
        for (int currentindex = 0; currentindex < itemOnGround.Count; currentindex++)
        {
            if (playerIndex == currentindex)
            {
                _body += $"+{ItemDatabase.itemsData[itemOnGround[playerIndex].itemType].name} \n";
            }
            else _body += $"-{ItemDatabase.itemsData[itemOnGround[playerIndex].itemType].name} \n";
        }
    }
}