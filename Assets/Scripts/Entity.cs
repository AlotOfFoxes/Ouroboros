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
    public int AC;


    //Position on the map
    public int depth;
     public Vector3Int gridPosition;

     //Equipment
     public List<item> inventory = new List<item>();
     public item EquipedOnHead = null;
     public item EquipedOnBody = null;
     public item EquipedOnRightHand = null;
     public item EquipedOnLeftHand = null;
     public item EquipedOnLegs = null;
     public item EquipedOnFeets = null;
     public item EquipedOnNeck = null;



}