using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;


public class Action
{
    Entity entity;
    Map currentMap;
    MessageLogManager log;
    WorldData worldData;

    public Action(Entity entity, MessageLogManager log, WorldData worldData)
    {
        this.entity = entity;
        this.currentMap = worldData.floors[entity.depth];
        this.log = log;
        this.worldData = worldData;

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
            case IntentType.GoUpStair:
                return TryGoUpstair();
            case IntentType.GoDownStair:
                return TryGoDownStair();
            case IntentType.EquipWeapon:
                return ActionState.NeedInput;
            case IntentType.EquipArmor:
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

    public ActionState TryGoDownStair()
    {
        if (currentMap.ThisTileType(entity.gridPosition) == TileTypes.Stairs)
        {
            log.AddToLog("You go down the stairs.");
            entity.depth += 1;
            if (worldData.floors[entity.depth] == null)
            {
                 worldData.CreateFloor(entity.depth);
                 entity.gridPosition = worldData.floors[entity.depth].playerSpawn;
                 currentMap = worldData.floors[entity.depth];
            }
            else
            {
                entity.gridPosition = worldData.floors[entity.depth].playerSpawn;
                currentMap = worldData.floors[entity.depth];
            }
            return ActionState.Done;
        }
        else
        {
            log.AddToLog("No stairs to go down.");
            return ActionState.Failed;
        }
        
    }
    public ActionState TryGoUpstair()
    {
        if (currentMap.ThisTileType(entity.gridPosition) == TileTypes.Stairs)
        {
            log.AddToLog("You go up the stairs.");
            entity.depth -= 1;
            if (worldData.floors[entity.depth] == null)
            {
               worldData.CreateFloor(entity.depth);
               entity.gridPosition = worldData.floors[entity.depth].playerSpawn;
               currentMap = worldData.floors[entity.depth];
            }
            else
            {
                entity.gridPosition = worldData.floors[entity.depth].playerSpawn;
                currentMap = worldData.floors[entity.depth];
            }
            return ActionState.Done;
        }
        else
        {
            log.AddToLog("No stairs to go up.");
            return ActionState.Failed;
        }
    }

   
}

 public enum ActionState
    {
        Done,
        Failed,
        NeedInput
    }

