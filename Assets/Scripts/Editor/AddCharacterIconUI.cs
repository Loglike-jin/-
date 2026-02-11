using UnityEngine;
using UnityEditor;

/// <summary>
/// 캐릭터 아이콘 UI만 씬에 추가하는 에디터 메뉴.
/// </summary>
public static class AddCharacterIconUI
{
    [MenuItem("Tools/타로 로그라이크/UI/3. 캐릭터 아이콘 추가")]
    public static void Add()
    {
        var canvas = EditorCanvasHelper.GetOrCreateCanvas();
        var root = canvas.transform;

        var characterIconSprite = EditorCanvasHelper.LoadSprite("캐릭아이콘 공간.png");
        var characterIcon = EditorCanvasHelper.CreateUIPlaceholder(root, "CharacterIcon", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(80, 80), new Vector2(-52, -52), new Color(0.4f, 0.5f, 0.6f, 0.95f), characterIconSprite);
        characterIcon.gameObject.AddComponent<CharacterIconUI>();

        Selection.activeGameObject = characterIcon.gameObject;
        Undo.RegisterCreatedObjectUndo(characterIcon.gameObject, "Add CharacterIcon UI");
    }
}
