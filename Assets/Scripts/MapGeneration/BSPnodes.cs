using Unity.VisualScripting;
using UnityEngine;

public class BSPnodes
{
    public Area area; 
    public Area room;
    public BSPnodes childrenLeft;
    public BSPnodes childrenRight;

    public BSPnodes(Area area)
    {
        this.area = area;
    }

    public bool IsLeaf()
    {
        if(childrenLeft == null && childrenRight == null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}


