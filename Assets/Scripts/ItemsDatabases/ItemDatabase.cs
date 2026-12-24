using System.Collections.Generic;

public static class ItemDatabase
{
    public static Dictionary<ItemType, ItemData> itemsData = new Dictionary<ItemType, ItemData>()
    {
        { ItemType.Dagger, new ItemData {
            name = "dagger", description = "A short blade.",
            weight = 10, category = ItemCategory.Weapon, symbol = '/' } },
        { ItemType.LeatherArmor, new ItemData {
            name = "leather armor", description = "A leather armor adorned with the sign of the sun",
            weight = 25, category = ItemCategory.Armor, symbol = '#' } },
    };
}