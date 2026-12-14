using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Player player;
    void Start()
    {
        transform.position = new Vector3Int(player.gridPosition.x,player.gridPosition.y,-10 );
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3Int(player.gridPosition.x , player.gridPosition.y, -10 );
    }
}
