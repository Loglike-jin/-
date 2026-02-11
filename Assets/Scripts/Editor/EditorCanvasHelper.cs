using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

/// <summary>
/// Unity Editor에서 Canvas와 UI 요소를 쉽게 생성하는 헬퍼 클래스.
/// </summary>
public static class EditorCanvasHelper
{
    /// <summary>
    /// 씬에 Canvas가 있으면 가져오고, 없으면 생성합니다.
    /// </summary>
    public static Canvas GetOrCreateCanvas()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            var canvasGo = new GameObject("Canvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // EventSystem도 필요하면 생성
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystemGo = new GameObject("EventSystem");
                eventSystemGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }
        return canvas;
    }

    /// <summary>
    /// UI 패널을 생성합니다.
    /// </summary>
    public static RectTransform CreateUIPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPosition)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = sizeDelta;
        rect.anchoredPosition = anchoredPosition;
        
        return rect;
    }

    /// <summary>
    /// UI 이미지를 생성합니다.
    /// </summary>
    public static Image CreateUIImage(Transform parent, string name, Color color, Sprite sprite = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        var image = go.AddComponent<Image>();
        image.color = color;
        if (sprite != null)
            image.sprite = sprite;
        
        return image;
    }

    /// <summary>
    /// UI 플레이스홀더(배경색 + 선택적 스프라이트)를 생성합니다.
    /// </summary>
    public static RectTransform CreateUIPlaceholder(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPosition, Color backgroundColor, Sprite sprite = null)
    {
        var panel = CreateUIPanel(parent, name, anchorMin, anchorMax, sizeDelta, anchoredPosition);
        
        var image = panel.gameObject.AddComponent<Image>();
        image.color = backgroundColor;
        if (sprite != null)
            image.sprite = sprite;
        
        return panel;
    }

    /// <summary>
    /// Assets/Sprite/UI 폴더에서 스프라이트를 로드합니다.
    /// </summary>
    public static Sprite LoadSprite(string spriteName, string subFolder = "")
    {
        string path = "Assets/Sprite/UI";
        if (!string.IsNullOrEmpty(subFolder))
            path += "/" + subFolder;
        path += "/" + spriteName;
        
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            // 텍스처로 시도
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null)
            {
                Debug.LogWarning($"스프라이트를 찾을 수 없지만 텍스처는 발견됨: {path}. 스프라이트로 임포트되었는지 확인하세요.");
            }
            else
            {
                Debug.LogWarning($"스프라이트를 찾을 수 없음: {path}");
            }
        }
        
        return sprite;
    }
}
