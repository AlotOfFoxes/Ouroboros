using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public class ItemSpriteDatabase : MonoBehaviour
{   
   [SerializeField] public List<ItemArt> itemSprite = new List<ItemArt>();
    public Dictionary<ItemType, TileBase> lookup = new Dictionary<ItemType, TileBase>();

    void Awake()
    {
        foreach (ItemArt item in itemSprite)
        {
            lookup.Add(item.key , item.sprite);
        }
    }
}