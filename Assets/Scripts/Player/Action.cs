using UnityEditor.Rendering;
using UnityEngine;


public class Action
{
    Entity entity;
    Map currentMap;
    MessageLogManager log;

    public Action(Entity entity, Map currentMap, MessageLogManager log)
    {
        this.entity = entity;
        this.currentMap = currentMap;
        this.log = log;
    }

    public ActionState TryAction(Intent intent)
    {
        switch (intent.action)
        {
            case IntentType.Move:
                return TryMove(intent.direction);
            case IntentType.Wait:
                log.AddToLog("You wait");
                return ActionState.Done;
            case IntentType.Grab:
                return TryGrab();
            case IntentType.CloseDoor:
                log.AddToLog("You close a door");
                return ActionState.Done;
            case IntentType.OpenInventory:
                return ActionState.NeedInput;
            case IntentType.Drop:
                return ActionState.NeedInput;
            default:
                log.AddToLog("Unnassigned key");
                return ActionState.Failed;
        }
    }

    public ActionState TryMove(Vector3Int direction)
    {
        if (currentMap.IsPassable(entity.gridPosition + direction))
        {
            entity.gridPosition += direction;
            return ActionState.Done;
        }
        else
        {
            return ActionState.Failed;
        }
    }

    public ActionState TryGrab()
    {
        if (currentMap.HasItem(entity.gridPosition) == Map.AmountOfItem.Single)
        {
            item selectedObject = currentMap.TakeItem(entity.gridPosition, 0);
            entity.inventory.Add(selectedObject);
            log.AddToLog($"You grab the {ItemDatabase.itemsData[selectedObject.itemType].name}");
            return ActionState.Done;
        }
        if (currentMap.HasItem(entity.gridPosition) == Map.AmountOfItem.Multiple)
        {
            return ActionState.NeedInput;
        }
        else
        {
            log.AddToLog("There's nothing to grab!");
            return ActionState.Failed;
        }
    }

    public void transferItem(int index)
    {
        item selectedObject = currentMap.TakeItem(entity.gridPosition, index);
        entity.inventory.Add(selectedObject);
    }

   
}

 public enum ActionState
    {
        Done,
        Failed,
        NeedInput
    }

