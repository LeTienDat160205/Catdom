using UnityEngine;
using UnityEngine.InputSystem;

// Translates a pointer gesture into a one-cell move for the selected hole.
public class HoleSwipeInput : MonoBehaviour
{
    [SerializeField] private LevelSetup levelSetup;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private float minimumSwipePixels = 40f;

    private Vector2 startPosition;
    private HoleController selectedHole;
    private bool isPressing;

    private void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            ReadPointer(Touchscreen.current.primaryTouch.press.wasPressedThisFrame,
                false, Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else if (isPressing && Touchscreen.current != null &&
                 Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            ReadPointer(false, true, Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else if (Mouse.current != null)
        {
            ReadPointer(Mouse.current.leftButton.wasPressedThisFrame,
                Mouse.current.leftButton.wasReleasedThisFrame,
                Mouse.current.position.ReadValue());
        }
    }

    private void ReadPointer(bool pressed, bool released, Vector2 screenPosition)
    {
        if (pressed)
        {
            startPosition = screenPosition;
            selectedHole = FindHoleAt(screenPosition);
            isPressing = true;
        }

        if (!released || !isPressing)
            return;

        isPressing = false;
        Vector2 delta = screenPosition - startPosition;

        if (selectedHole != null && delta.magnitude >= minimumSwipePixels)
        {
            Vector2Int direction = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? (delta.x > 0 ? Vector2Int.right : Vector2Int.left)
                : (delta.y > 0 ? Vector2Int.up : Vector2Int.down);
            selectedHole.Slide(direction);
        }

        selectedHole = null;
    }

    private HoleController FindHoleAt(Vector2 screenPosition)
    {
        if (levelSetup == null || !levelSetup.IsReady || gridManager == null || gameCamera == null)
            return null;

        float distance = Mathf.Abs(gameCamera.transform.position.z - gridManager.transform.position.z);
        Vector3 world = gameCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, distance));
        Vector2Int position = gridManager.WorldToGrid(world);

        foreach (HoleController hole in levelSetup.Holes)
            if (hole.CurrentPosition == position)
                return hole;
        return null;
    }
}
