using UnityEngine;

/// <summary>
/// 체력바 루트에 붙이면, 여기서 크기·위치만 바꿔도 장식과 체력바가 같이 변경됨.
/// (자식들은 부모에 꽉 차게 잡혀 있어서 루트만 조절하면 됨)
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class HealthBarSizeController : MonoBehaviour
{
    [Header("크기")]
    [SerializeField] private Vector2 size = new Vector2(240f, 32f);

    [Header("위치 (Anchored Position)")]
    [SerializeField] private Vector2 position = new Vector2(160f, -24f);

    private RectTransform _rect;

    /// <summary> 체력바 전체 크기 (넓이, 높이). </summary>
    public Vector2 Size
    {
        get => size;
        set { size = value; Apply(); }
    }

    /// <summary> 체력바 위치 (Anchored Position). </summary>
    public Vector2 Position
    {
        get => position;
        set { position = value; Apply(); }
    }

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    private void OnValidate()
    {
        if (_rect == null) _rect = GetComponent<RectTransform>();
        if (_rect != null) Apply();
    }

    private void Apply()
    {
        if (_rect == null) return;
        _rect.sizeDelta = size;
        _rect.anchoredPosition = position;
    }
}
