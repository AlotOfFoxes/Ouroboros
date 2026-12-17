using System.Collections.Generic;

public static class ItemDatabase
{
    public static Dictionary<ItemType, ItemData> itemsData = new Dictionary<ItemType, ItemData>()
    {
        { ItemType.Dagger, new ItemData {
            name = "dagger", description = "A short blade.",
            weight = 10, category = ItemCategory.Weapon, symbol = '/' } },
    };
}