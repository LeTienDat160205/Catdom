using System.Collections.Generic;
using UnityEngine;

// Coordinates creation and completion; the grid owns cells and pieces own movement.
public class LevelSetup : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private PiecePrefabCatalog prefabCatalog;
    [SerializeField] private Transform catContainer;
    [SerializeField] private Transform holeContainer;

    private readonly List<HoleController> holes = new List<HoleController>();
    private int remainingCats;

    public bool IsComplete { get; private set; }
    public bool IsReady { get; private set; }
    public IReadOnlyList<HoleController> Holes => holes;

    private void Start()
    {
        if (!Validate())
        {
            Debug.LogError("LevelSetup: Invalid level data, positions, capacities or prefab mappings.", this);
            return;
        }

        gridManager.Initialize(levelData.width, levelData.height);

        foreach (HolePlacement placement in levelData.holes)
        {
            HoleController hole = Instantiate(prefabCatalog.GetHole(placement.color),
                gridManager.GridToWorld(placement.position), Quaternion.identity, holeContainer);
            hole.Initialize(gridManager, this, placement.position, placement.capacity);
            holes.Add(hole);
        }

        foreach (CatPlacement placement in levelData.cats)
        {
            Cat cat = Instantiate(prefabCatalog.GetCat(placement.color),
                gridManager.GridToWorld(placement.position), Quaternion.identity, catContainer);
            cat.Initialize(placement.position);
            gridManager.TryOccupy(placement.position, cat.gameObject);
            remainingCats++;
        }

        IsReady = true;
        Debug.Log($"Level ready: {remainingCats} cats, {holes.Count} holes.");
    }

    private bool Validate()
    {
        if (levelData == null || gridManager == null || prefabCatalog == null ||
            levelData.width < 1 || levelData.height < 1 ||
            levelData.cats == null || levelData.holes == null || levelData.holes.Length == 0 ||
            levelData.cats.Length == 0)
            return false;

        HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();
        Dictionary<CatColor, int> catCounts = new Dictionary<CatColor, int>();
        Dictionary<CatColor, int> capacities = new Dictionary<CatColor, int>();

        foreach (HolePlacement placement in levelData.holes)
        {
            if (placement == null || !InBounds(placement.position) ||
                !occupied.Add(placement.position) || placement.capacity < 1 ||
                prefabCatalog.GetHole(placement.color) == null)
                return false;
            capacities.TryGetValue(placement.color, out int count);
            capacities[placement.color] = count + placement.capacity;
        }

        foreach (CatPlacement placement in levelData.cats)
        {
            if (placement == null || !InBounds(placement.position) ||
                !occupied.Add(placement.position) || prefabCatalog.GetCat(placement.color) == null)
                return false;
            catCounts.TryGetValue(placement.color, out int count);
            catCounts[placement.color] = count + 1;
        }

        foreach (KeyValuePair<CatColor, int> group in catCounts)
        {
            capacities.TryGetValue(group.Key, out int capacity);
            if (capacity < group.Value)
                return false;
        }

        return true;
    }

    private bool InBounds(Vector2Int p) =>
        p.x >= 0 && p.y >= 0 && p.x < levelData.width && p.y < levelData.height;

    public bool IsOtherHoleAt(Vector2Int position, HoleController movingHole)
    {
        foreach (HoleController hole in holes)
            if (hole != movingHole && hole.CurrentPosition == position)
                return true;
        return false;
    }

    public void CatCollected()
    {
        if (!IsReady || IsComplete || remainingCats <= 0)
            return;

        remainingCats--;
        if (remainingCats == 0)
        {
            IsComplete = true;
            Debug.Log("Level complete!");
        }
    }
}
