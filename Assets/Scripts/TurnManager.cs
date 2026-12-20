using NUnit.Framework;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public GridManager gridManager;
    public bool isPlayerTurn;


    public void EndTurn()
    {
        Debug.Log("turn Ended");
        isPlayerTurn = false;
        gridManager.RefreshEverything();
        isPlayerTurn = true;
    }

}