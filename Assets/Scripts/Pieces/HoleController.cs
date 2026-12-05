using UnityEngine;

public class HoleController : MonoBehaviour
{
    [SerializeField] private CatColor color;
    [SerializeField] private Vector2Int startPosition;
    [SerializeField, Min(1)] private int capacity = 3;

    private GridManager gridManager;
    private LevelSetup levelSetup;
    private Vector2Int currentPosition;
    private int collectedCount;

    public Vector2Int StartPosition => startPosition;
    public Vector2Int CurrentPosition => currentPosition;
    public CatColor Color => color;

    public void Initialize(GridManager grid, LevelSetup level, Vector2Int position, int holeCapacity)
    {
        gridManager = grid;
        levelSetup = level;
        startPosition = position;
        currentPosition = position;
        capacity = holeCapacity;
        collectedCount = 0;

        transform.position = gridManager.GridToWorld(currentPosition);
    }

    public void Slide(Vector2Int direction)
    {
        if (gridManager == null || levelSetup == null)
            return;

        //if (collectedCount >= capacity || !levelSetup.IsReady || levelSetup.IsComplete)
        //    return;
        if (!levelSetup.IsReady || levelSetup.IsComplete)
            return;

        if (direction == Vector2Int.zero)
            return;

        Vector2Int nextPosition = currentPosition + direction;

        // Ra ngoài lưới: đứng yên.
        if (!gridManager.IsInsideGrid(nextPosition))
            return;

        if (levelSetup.IsOtherHoleAt(nextPosition, this))
            return;

        GridCell nextCell = gridManager.GetCell(nextPosition);

        if (!nextCell.IsEmpty)
        {
            Cat cat = nextCell.Occupant.GetComponent<Cat>();

            // Mèo khác màu hoặc vật khác: đứng yên.
            if (cat == null || cat.Color != color)
                return;

            nextCell.Clear();
            Destroy(cat.gameObject);

            collectedCount++;
            levelSetup.CatCollected();

            Debug.Log($"Hố đã thu {collectedCount}/{capacity} mèo.");
        }

        currentPosition = nextPosition;
        transform.position = gridManager.GridToWorld(currentPosition);
    }
}
