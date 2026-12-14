using UnityEngine;

public class Area
    {
        public Vector3Int startPosition;
        public Vector3Int endPosition;
        public Area(Vector3Int start, Vector3Int end)
        {
            startPosition = start;
            endPosition = end;
        }
    }