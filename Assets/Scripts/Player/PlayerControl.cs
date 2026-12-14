using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerControl : MonoBehaviour
{
    public Tilemap tilemap;
    public TurnManager turnManager;
    public Player player;
    public Map currentMap;
    public MessageLogManager log;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        player.gridPosition = currentMap.playerSpawn;
        transform.position = tilemap.GetCellCenterWorld(player.gridPosition);
    }

    // Update is called once per frame
    void Update()
    {
        if (ListenForInput())
        {
            turnManager.EndTurn();
            Debug.Log("Turn as ended :3");
        }
        
    }

    public bool ListenForInput()
    {
        foreach (char c in Input.inputString)
        {
            if (KeyBindings.keybindings.TryGetValue(c, out Intent intent))
            {
                return TryAction(intent);
            }
            
        }
        return false;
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
            default:
                log.AddToLog("Unnassigned key");
                return false;
        }
    }

    public bool TryMove(Vector3Int direction)
    {
        if (currentMap.IsPassable(player.gridPosition + direction))
            {
                player.gridPosition += direction;
                transform.position = tilemap.GetCellCenterWorld(player.gridPosition);
                return true;
            }
        else
        {
            return false;
        }
    }

    public bool TryGrab()
    {
        if (currentMap.HasItem(player.gridPosition) == Map.AmountOfItem.Single)
            {
                item selectedObject = currentMap.TakeItem(player.gridPosition, 0);
                player.inventory.Add(selectedObject);
                log.AddToLog($"You grab the {ItemDatabase.itemsData[selectedObject.itemType].name}");
                return true;
            }
        if (currentMap.HasItem(player.gridPosition) == Map.AmountOfItem.Multiple)
        {
            return false;
        }
        else
        {
            log.AddToLog("There's nothing to grab!");
            return false;
        }
    }
    public void getMap(Map map)
    {
        currentMap = map;
    }
}

