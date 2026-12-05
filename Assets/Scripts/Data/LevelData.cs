using System;
using UnityEngine;

[Serializable]
public class CatPlacement
{
    public CatColor color;
    public Vector2Int position;
}

[Serializable]
public class HolePlacement
{
    public CatColor color;
    public Vector2Int position;
    [Min(1)] public int capacity = 1;
}

[CreateAssetMenu(fileName = "Level", menuName = "Catdom/Level Data")]
public class LevelData : ScriptableObject
{
    [Min(1)] public int width = 6;
    [Min(1)] public int height = 7;
    public CatPlacement[] cats = Array.Empty<CatPlacement>();
    public HolePlacement[] holes = Array.Empty<HolePlacement>();
}
