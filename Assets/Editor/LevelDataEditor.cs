using UnityEditor;
using UnityEngine;

// Editor-only presentation of LevelData. Gameplay still reads the same arrays.
[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    private enum Brush { Cat, Hole, Erase }

    private Brush brush;
    private CatColor selectedColor;
    private int holeCapacity = 1;
    private bool showRawData;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty width = serializedObject.FindProperty("width");
        SerializedProperty height = serializedObject.FindProperty("height");
        SerializedProperty cats = serializedObject.FindProperty("cats");
        SerializedProperty holes = serializedObject.FindProperty("holes");

        bool wasEnabled = GUI.enabled;
        GUI.enabled = wasEnabled && !Application.isPlaying;

        EditorGUILayout.PropertyField(width);
        EditorGUILayout.PropertyField(height);
        width.intValue = Mathf.Max(1, width.intValue);
        height.intValue = Mathf.Max(1, height.intValue);

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Design board", EditorStyles.boldLabel);
        brush = (Brush)EditorGUILayout.EnumPopup("Place", brush);
        if (brush != Brush.Erase)
            selectedColor = (CatColor)EditorGUILayout.EnumPopup("Color", selectedColor);
        if (brush == Brush.Hole)
            holeCapacity = Mathf.Max(1, EditorGUILayout.IntField("Hole capacity", holeCapacity));

        EditorGUILayout.HelpBox("Click a cell to place/replace. Right-click to erase. " +
            "Bottom-left is (0, 0); each cell holds one piece.", MessageType.Info);

        DrawBoard(width.intValue, height.intValue, cats, holes);

        if (CountOutOfBounds(width.intValue, height.intValue, cats, holes) > 0)
            EditorGUILayout.HelpBox("Some pieces are outside the resized board. " +
                "Remove or reposition them in Raw data below.", MessageType.Warning);

        EditorGUILayout.Space(8);
        showRawData = EditorGUILayout.Foldout(showRawData, "Raw data / coordinates", true);
        if (showRawData)
        {
            EditorGUILayout.PropertyField(cats, true);
            EditorGUILayout.PropertyField(holes, true);
        }

        serializedObject.ApplyModifiedProperties();
        GUI.enabled = wasEnabled;
    }

    private void DrawBoard(int width, int height, SerializedProperty cats, SerializedProperty holes)
    {
        float available = Mathf.Max(1f, EditorGUIUtility.currentViewWidth - 42f);
        float cellSize = Mathf.Clamp(Mathf.Floor(available / width), 18f, 46f);
        float boardWidth = width * cellSize + 24f;
        float boardHeight = height * cellSize + 20f;

        // A wide board stays usable in a narrow Inspector.
        using (var scroll = new EditorGUILayout.ScrollViewScope(
                   boardScroll, GUILayout.Height(Mathf.Min(boardHeight + 18f, 420f))))
        {
            boardScroll = scroll.scrollPosition;
            Rect board = GUILayoutUtility.GetRect(boardWidth, boardHeight,
                GUILayout.Width(boardWidth), GUILayout.Height(boardHeight));

            for (int x = 0; x < width; x++)
                GUI.Label(new Rect(board.x + 24f + x * cellSize, board.y, cellSize, 18f),
                    x.ToString(), EditorStyles.centeredGreyMiniLabel);

            for (int y = height - 1; y >= 0; y--)
            {
                GUI.Label(new Rect(board.x, board.y + 20f + (height - 1 - y) * cellSize,
                    22f, cellSize), y.ToString(), EditorStyles.centeredGreyMiniLabel);
                for (int x = 0; x < width; x++)
                {
                    Vector2Int position = new Vector2Int(x, y);
                    Rect rect = new Rect(board.x + 24f + x * cellSize,
                        board.y + 20f + (height - 1 - y) * cellSize, cellSize - 1, cellSize - 1);

                    SerializedProperty cat = FindAt(cats, position);
                    SerializedProperty hole = FindAt(holes, position);
                    SerializedProperty piece = cat ?? hole;
                    CatColor color = piece == null ? selectedColor :
                        (CatColor)piece.FindPropertyRelative("color").enumValueIndex;

                    Color oldColor = GUI.backgroundColor;
                    GUI.backgroundColor = piece == null ? Color.white : ColorFor(color);
                    string label = cat != null ? "C" : hole != null ? "H" : "+";
                    string tooltip = $"({x}, {y})";
                    if (cat != null) tooltip += $" Cat {color}";
                    if (hole != null) tooltip += $" Hole {color}, capacity " +
                        hole.FindPropertyRelative("capacity").intValue;

                    if (GUI.Button(rect, new GUIContent(label, tooltip)))
                        Paint(position, cats, holes);
                    GUI.backgroundColor = oldColor;

                    Event evt = Event.current;
                    if (evt.type == EventType.MouseDown && evt.button == 1 && rect.Contains(evt.mousePosition))
                    {
                        RemoveAt(position, cats, holes);
                        evt.Use();
                    }
                }
            }
        }

        EditorGUILayout.LabelField($"C: cat    H: hole    Board: {width} x {height}", EditorStyles.miniLabel);
    }

    private Vector2 boardScroll;

    private void Paint(Vector2Int position, SerializedProperty cats, SerializedProperty holes)
    {
        RemoveAt(position, cats, holes);
        if (brush == Brush.Erase)
            return;

        SerializedProperty list = brush == Brush.Cat ? cats : holes;
        int index = list.arraySize;
        list.InsertArrayElementAtIndex(index);
        SerializedProperty entry = list.GetArrayElementAtIndex(index);
        entry.FindPropertyRelative("position").vector2IntValue = position;
        entry.FindPropertyRelative("color").enumValueIndex = (int)selectedColor;
        if (brush == Brush.Hole)
            entry.FindPropertyRelative("capacity").intValue = holeCapacity;
    }

    private static void RemoveAt(Vector2Int position, SerializedProperty cats, SerializedProperty holes)
    {
        RemoveFrom(cats, position);
        RemoveFrom(holes, position);
    }

    private static void RemoveFrom(SerializedProperty list, Vector2Int position)
    {
        for (int i = list.arraySize - 1; i >= 0; i--)
            if (list.GetArrayElementAtIndex(i).FindPropertyRelative("position").vector2IntValue == position)
                list.DeleteArrayElementAtIndex(i);
    }

    private static SerializedProperty FindAt(SerializedProperty list, Vector2Int position)
    {
        for (int i = 0; i < list.arraySize; i++)
        {
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            if (entry.FindPropertyRelative("position").vector2IntValue == position)
                return entry;
        }
        return null;
    }

    private static int CountOutOfBounds(int width, int height, SerializedProperty cats, SerializedProperty holes)
    {
        return CountOutside(cats, width, height) + CountOutside(holes, width, height);
    }

    private static int CountOutside(SerializedProperty list, int width, int height)
    {
        int count = 0;
        for (int i = 0; i < list.arraySize; i++)
        {
            Vector2Int p = list.GetArrayElementAtIndex(i).FindPropertyRelative("position").vector2IntValue;
            if (p.x < 0 || p.y < 0 || p.x >= width || p.y >= height)
                count++;
        }
        return count;
    }

    private static Color ColorFor(CatColor color)
    {
        switch (color)
        {
            case CatColor.Red: return new Color(1f, .48f, .48f);
            case CatColor.Blue: return new Color(.48f, .7f, 1f);
            case CatColor.Green: return new Color(.5f, .85f, .55f);
            case CatColor.Yellow: return new Color(1f, .88f, .4f);
            case CatColor.Purple: return new Color(.75f, .55f, 1f);
            case CatColor.Orange: return new Color(1f, .66f, .36f);
            default: return Color.white;
        }
    }
}
