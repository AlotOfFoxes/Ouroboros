using UnityEngine;
using System.Collections.Generic;

public class Entity
{   
     public int health;
    public int maxHealth;
    //Stats
    public int strenght;
    public int consitution;
    public int dexterity;
    public int charisma;
    public int intelligence;
    public int wisdom;
    //Position on the map
    public int depth;
     public Vector3Int gridPosition;
     public List<item> inventory = new List<item>();
}