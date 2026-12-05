using System.Collections.Generic;
using UnityEngine;

public class RandomCatSpawner : MonoBehaviour
{
    [SerializeField] private Cat catPrefab;
    [SerializeField, Min(1)] private int catCount = 3;
    [SerializeField] private Transform catContainer;

    public int Spawn(GridManager grid, Vector2Int holeStartPosition)
    {
        if (catPrefab == null)
        {
            Debug.LogError("RandomCatSpawner: Chưa gán Cat Prefab.");
            return 0;
        }

        List<Vector2Int> availablePositions = new List<Vector2Int>();

        // Tìm các ô trống, trừ ô bắt đầu của hố.
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);

                if (position == holeStartPosition)
                    continue;

                if (grid.IsCellEmpty(position))
                    availablePositions.Add(position);
            }
        }

        int amountToSpawn = Mathf.Min(catCount, availablePositions.Count);

        for (int i = 0; i < amountToSpawn; i++)
        {
            // Chọn một ô ngẫu nhiên rồi loại ô đó khỏi danh sách.
            int randomIndex = Random.Range(0, availablePositions.Count);
            Vector2Int position = availablePositions[randomIndex];
            availablePositions.RemoveAt(randomIndex);

            Cat cat = Instantiate(
                catPrefab,
                grid.GridToWorld(position),
                Quaternion.identity,
                catContainer
            );

            cat.name = $"Cat_{i}_{position.x}_{position.y}";

            if (!grid.TryOccupy(position, cat.gameObject))
            {
                Debug.LogError($"Không thể đặt mèo vào ô {position}.");
                Destroy(cat.gameObject);
                continue;
            }
        }

        return amountToSpawn;
    }
}