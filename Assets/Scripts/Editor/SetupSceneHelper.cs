using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// 메뉴에서 "캐릭터 추가" / "UI 캔버스 + 이미지 추가"를 한 번에 할 수 있는 헬퍼.
/// 메뉴: Tools > 타로 로그라이크 > 씬 설정
/// </summary>
public static class SetupSceneHelper
{
    [MenuItem("Tools/타로 로그라이크/1. 캐릭터 오브젝트 추가 (횡스크롤)")]
    public static void AddCharacter()
    {
        var go = new GameObject("Player");
        go.AddComponent<SpriteRenderer>();
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 5.5f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = go.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.8f, 1.6f);
        go.AddComponent<SimpleCharacterController>();

        var reader = go.AddComponent<PlayerInputReader>();
        var inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        if (inputAsset != null)
        {
            var so = new SerializedObject(reader);
            so.FindProperty("inputActions").objectReferenceValue = inputAsset;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        go.transform.position = Vector3.zero;
        go.tag = "Player";
        Selection.activeGameObject = go;
        Undo.RegisterCreatedObjectUndo(go, "Add Player");
    }

    [MenuItem("Tools/타로 로그라이크/2. UI 캔버스 + 이미지 추가")]
    public static void AddUICanvasWithImage()
    {
        
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var imageGo = new GameObject("UI_Image");
        imageGo.transform.SetParent(canvasGo.transform, false);
        var rect = imageGo.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(200, 200);
        rect.anchoredPosition = Vector2.zero;
        imageGo.AddComponent<Image>().color = Color.white;

        Selection.activeGameObject = imageGo;
        Undo.RegisterCreatedObjectUndo(canvasGo, "Add Canvas with Image");
    }

}
