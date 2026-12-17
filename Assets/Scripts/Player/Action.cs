using UnityEditor.Rendering;
using UnityEngine;


public class Action
{
    Entity entity;
    Map currentMap;
    MessageLogManager log;
    PlayerControl playerControl;
    
    public Action(Entity entity, Map currentMap, MessageLogManager log)
    {
        this.entity = entity;
        this.currentMap = currentMap;
        this.log = log;
    }

        public bool TryAction(Intent intent)
    {   
        switch (intent.action)
        {
            case IntentType.Move:
                return TryMove(intent.direction);
            case IntentType.Wait:
                log.AddToLog("You wait");
                return true;
            case IntentType.Grab:
                return TryGrab();
            case IntentType.CloseDoor:
                log.AddToLog("You close a door");
                return true;
            case IntentType.OpenInventory:
                return false;
            default:
                log.AddToLog("Unnassigned key");
                return false;
        }
    }

    public bool TryMove(Vector3Int direction)
    {
        if (currentMap.IsPassable(entity.gridPosition + direction))
            {
                entity.gridPosition += direction;
                return true;
            }
        else
        {
            return false;
        }
    }

    public bool TryGrab()
    {
        if (currentMap.HasItem(entity.gridPosition) == Map.AmountOfItem.Single)
            {
                item selectedObject = currentMap.TakeItem(entity.gridPosition, 0);
                entity.inventory.Add(selectedObject);
                log.AddToLog($"You grab the {ItemDatabase.itemsData[selectedObject.itemType].name}");
                return true;
            }
        if (currentMap.HasItem(entity.gridPosition) == Map.AmountOfItem.Multiple)
        {
            return false;
        }
        else
        {
            log.AddToLog("There's nothing to grab!");
            return false;
        }
    }
}