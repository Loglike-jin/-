using UnityEngine;
using UnityEditor;

/// <summary>
/// 미니맵 아이콘 UI만 씬에 추가하는 에디터 메뉴.
/// </summary>
public static class AddMinimapIconUI
{
    [MenuItem("Tools/타로 로그라이크/UI/4. 미니맵 아이콘 추가")]
    public static void Add()
    {
        var canvas = EditorCanvasHelper.GetOrCreateCanvas();
        var root = canvas.transform;

        var minimapSprite = EditorCanvasHelper.LoadSprite("미니맵.png");
        var minimapIcon = EditorCanvasHelper.CreateUIPlaceholder(root, "MinimapIcon", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(120, 120), new Vector2(-180, -70), new Color(0.15f, 0.2f, 0.25f, 0.9f), minimapSprite);
        minimapIcon.gameObject.AddComponent<MinimapIconUI>();

        Selection.activeGameObject = minimapIcon.gameObject;
        Undo.RegisterCreatedObjectUndo(minimapIcon.gameObject, "Add MinimapIcon UI");
    }
}
