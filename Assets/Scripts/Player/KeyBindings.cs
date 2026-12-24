using System.Collections.Generic;
using UnityEngine;

public static class KeyBindings
{
    public static Dictionary<char, Intent> keybindings = new Dictionary<char, Intent>()
    {
        {'g' , new Intent(IntentType.Grab)},
        {'c' , new Intent(IntentType.CloseDoor)},
        {'8', new Intent(IntentType.Move , Vector3Int.up)},
        {'9', new Intent(IntentType.Move , Vector3Int.up + Vector3Int.right)},
        {'6', new Intent(IntentType.Move , Vector3Int.right)},
        {'3', new Intent(IntentType.Move , Vector3Int.down + Vector3Int.right)},
        {'2', new Intent(IntentType.Move , Vector3Int.down)},
        {'1', new Intent(IntentType.Move , Vector3Int.down + Vector3Int.left)},
        {'4', new Intent(IntentType.Move , Vector3Int.left)},
        {'7', new Intent(IntentType.Move , Vector3Int.up + Vector3Int.left)},
        {'5', new Intent(IntentType.Wait)},
        {'i' , new Intent(IntentType.OpenInventory)},
        {'d' , new Intent(IntentType.Drop)},
        {'w' , new Intent(IntentType.EquipWeapon)},
        {'W' , new Intent(IntentType.EquipArmor)},
        {'>' , new Intent(IntentType.GoDownStair)},
        {'<' , new Intent(IntentType.GoUpStair)}

    };
}