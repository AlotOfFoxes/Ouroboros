using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerControl : MonoBehaviour
{
    public Tilemap tilemap;
    public TurnManager turnManager;
    public Map currentMap;
    public MessageLogManager log;
    //public Action action;
    public Player player;
    public Action action;
    
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        player.gridPosition = currentMap.playerSpawn;
        UpdatePlayerPosition();
    }
    // Update is called once per frame
    void Update()
    {
        if (ListenForInput())
        {
            UpdatePlayerPosition();
            turnManager.EndTurn();    
        }
        
    }

    public bool ListenForInput()
    {
        foreach (char c in Input.inputString)
        {
            if (KeyBindings.keybindings.TryGetValue(c, out Intent intent))
            {
                return action.TryAction(intent);
            }
            
        }
        return false;
    }
    public void getMap(Map map)
    {
        currentMap = map;
    }

    public void getPlayer(Player player)
    {
        this.player = player;
    }
    public void getAction(Action action)
    {
        this.action = action;
    }
    public void UpdatePlayerPosition()
    {
        transform.position = tilemap.GetCellCenterWorld(player.gridPosition);
    }
}

