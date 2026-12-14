using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    //CharacterInfo
    public string playerName;
    //Health
    public int health;
    public int maxHealth;
    //Stats
    public int strenght;
    public int consitution;
    public int dexterity;
    public int charisma;
    public int intelligence;
    public int wisdom;
    //Experience
    public int level;
    public float experience;
    //Position on the map
    public Vector3Int gridPosition = new Vector3Int(0, 0, 0);
    public int depth;
    [SerializeField] public List<item> inventory = new List<item>();
}

