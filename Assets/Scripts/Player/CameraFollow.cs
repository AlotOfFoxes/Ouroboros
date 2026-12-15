using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public PlayerControl player;

    Vector3 cameraSetBack = new Vector3(0,0,-10);
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        MoveCamera(player.transform.position);
    }

    public void MoveCamera(Vector3 playerPosition)
    {

        Vector3 cameraPosition = playerPosition + cameraSetBack;
        transform.position = cameraPosition;
    }
    public void CameraGetPlayer(PlayerControl player)
    {
        this.player = player; 
    }
}
