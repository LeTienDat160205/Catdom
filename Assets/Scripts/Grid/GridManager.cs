using System;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 8;
    [SerializeField] private float cellSize = 1f;

    [Header("References")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Transform cellContainer;

    private GridCell[,] grid;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;

    public void Initialize(int levelWidth, int levelHeight)
    {
        width = levelWidth;
        height = levelHeight;
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        grid = new GridCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);

                grid[x, y] = new GridCell(position);

                GameObject cell = Instantiate(cellPrefab, GridToWorld(position), Quaternion.identity, cellContainer);

                cell.name = $"Cell_{x}_{y}";
            }
        }
    }

    public Vector3 GridToWorld(Vector2Int position) // Chuyển đổi từ tọa độ lưới sang tọa độ thế giới
    {
        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;

        return transform.position + new Vector3(
            position.x * cellSize - offsetX,
            position.y * cellSize - offsetY,
            0f
        );
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition) // Chuyển đổi từ tọa độ thế giới sang tọa độ lưới (Doan nay chua hiểu???)
    {
        Vector3 local = worldPosition - transform.position;

        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;

        return new Vector2Int(
            Mathf.RoundToInt((local.x + offsetX) / cellSize),
            Mathf.RoundToInt((local.y + offsetY) / cellSize)
        );
    }

    public bool IsInsideGrid(Vector2Int position)
    {
        return (position.x >= 0 && position.x < width) && (position.y >= 0 && position.y < height);
    }

    public GridCell GetCell(Vector2Int position)
    {
        if (!IsInsideGrid(position))
            return null;

        return grid[position.x, position.y];
    }

    public bool IsCellEmpty(Vector2Int position)
    {
        GridCell cell = GetCell(position);

        return cell != null && cell.IsEmpty;
    }

    public bool TryOccupy(Vector2Int position, GameObject occupant)
    {
        GridCell cell = GetCell(position);

        return cell != null && cell.TrySetOccupant(occupant);
    }

    public bool TryMove(Vector2Int from, Vector2Int to)
    {
        GridCell source = GetCell(from);
        GridCell target = GetCell(to);

        if (source == null || target == null) // Check if either source or target cell is null
            return false;

        if (source.IsEmpty || !target.IsEmpty) // Chỗ định di chuyển trống hoặc chỗ định di chuyển đến k trống 
            return false;

        int distance = Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y);

        if (distance != 1) //Nếu khoảng cách giữa hai ô không phải là 1 (không liền kề nhau)
            return false;

        GameObject occupant = source.Occupant;

        if (!target.TrySetOccupant(occupant))
            return false;

        source.Clear();

        return true;
    }
}
