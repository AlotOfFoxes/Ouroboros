using UnityEngine;

public class Intent
{
    public readonly IntentType action;
    public Vector3Int direction;
    public Intent(IntentType action, Vector3Int direction = default)
    {
        this.action = action;
        this.direction = direction;
    }
    
}
public enum IntentType
    {
        None,
        Grab,
        CloseDoor,
        Wield,
        Wear,
        OpenDoor,
        Move,
        Wait,
        OpenInventory,
        Confirm,
        Quit,
        Drop,
        GoUpStair,
        GoDownStair,
        EquipWeapon,
        EquipArmor

    }