using Unity.VisualScripting;

public class ItemData
{
    
    public string name;
    public string description;
    public int weight;
    public int maxCharge;

    public ItemCategory category;
    public string spriteID;

    public char symbol;

    public ItemData()
    {
        
    }

}

public enum ItemCategory
{
    Weapon,
    Tool,
    Food,
    Potion,
    Armor 
}