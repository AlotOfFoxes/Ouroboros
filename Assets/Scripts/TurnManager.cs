using NUnit.Framework;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public GridManager gridManager;
    public bool isPlayerTurn;


    public void EndTurn()
    {
        isPlayerTurn = false;
        gridManager.RefreshEverything();
        isPlayerTurn = true;
    }

}