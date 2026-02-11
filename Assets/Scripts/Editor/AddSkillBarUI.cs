using UnityEngine;
using UnityEditor;

/// <summary>
/// 스킬바 UI만 씬에 추가하는 에디터 메뉴.
/// </summary>
public static class AddSkillBarUI
{
    [MenuItem("Tools/타로 로그라이크/UI/2. 스킬바 추가")]
    public static void Add()
    {
        var canvas = EditorCanvasHelper.GetOrCreateCanvas();
        var root = canvas.transform;

        var skillBarSprite = EditorCanvasHelper.LoadSprite("스킬바아이콘.png");
        var skillBar = EditorCanvasHelper.CreateUIPlaceholder(root, "SkillBar", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(400, 56), new Vector2(0, 28), new Color(0.2f, 0.2f, 0.3f, 0.9f), skillBarSprite);
        skillBar.gameObject.AddComponent<SkillBarUI>();

        Selection.activeGameObject = skillBar.gameObject;
        Undo.RegisterCreatedObjectUndo(skillBar.gameObject, "Add SkillBar UI");
    }
}
