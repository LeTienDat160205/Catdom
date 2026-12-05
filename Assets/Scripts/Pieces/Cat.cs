using UnityEngine;

public class Cat : MonoBehaviour
{
    [SerializeField] private CatColor color;
    [SerializeField] private Vector2Int gridPosition;

    public CatColor Color => color;
    public Vector2Int GridPosition => gridPosition;

    public void Initialize(Vector2Int position)
    {
        gridPosition = position;
    }
}
