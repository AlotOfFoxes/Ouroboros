using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Tilemaps;


public class TileSpriteDatabase : MonoBehaviour
{   
   [SerializeField] public List<TileArt> TileSprite = new List<TileArt>();
    public Dictionary<TileTypes, TileBase> lookup = new Dictionary<TileTypes, TileBase>();

    void Awake()
    {
        foreach (TileArt tileArt in TileSprite)
        {
            lookup.Add(tileArt.key , tileArt.tile);
        }
    }
}


