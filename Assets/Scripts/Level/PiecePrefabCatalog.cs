using System;
using UnityEngine;

public class PiecePrefabCatalog : MonoBehaviour
{
    [Serializable]
    private class CatEntry
    {
        public CatColor color;
        public Cat prefab;
    }

    [Serializable]
    private class HoleEntry
    {
        public CatColor color;
        public HoleController prefab;
    }

    [SerializeField] private CatEntry[] cats = Array.Empty<CatEntry>();
    [SerializeField] private HoleEntry[] holes = Array.Empty<HoleEntry>();

    public Cat GetCat(CatColor color)
    {
        foreach (CatEntry entry in cats)
            if (entry.color == color && entry.prefab != null && entry.prefab.Color == color)
                return entry.prefab;
        return null;
    }

    public HoleController GetHole(CatColor color)
    {
        foreach (HoleEntry entry in holes)
            if (entry.color == color && entry.prefab != null && entry.prefab.Color == color)
                return entry.prefab;
        return null;
    }
}
