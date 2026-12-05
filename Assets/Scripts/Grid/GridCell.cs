
using UnityEngine;

public class GridCell
{
    public Vector2Int Position { get; private set; }
    public GameObject Occupant { get; private set; }
    public bool IsEmpty
    {
        get
        {
            return Occupant == null;
        }
    }

    public GridCell(Vector2Int position)
    {
        Position = position;
    }

    public bool TrySetOccupant(GameObject occupant) // Kiem tra xem ô có trống không trước khi đặt occupant
    {
        if (!IsEmpty || occupant == null)
        {
            return false;
        }
        Occupant = occupant;
        return true;
    }

    public void Clear() // Xóa occupant khỏi ô
    {
        Occupant = null;
    }
}