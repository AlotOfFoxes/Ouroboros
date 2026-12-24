using System;

public class item
{
    public ItemType itemType;
    public int amount;
    public int charges;

    public item(ItemType itemType)
    {
        this.itemType = itemType;
        //charges =  
    }
    
}

public enum ItemType
{
    None,
    Dagger,
    LeatherArmor
}

