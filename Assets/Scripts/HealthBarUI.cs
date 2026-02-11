using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (레거시) 예전 체력바용. 새로 만드는 체력바는 HealthUI + 5% 단위 비율 이미지 사용.
/// 체력바 UI. "가득 찬 체력바" 이미지 하나를 쓰고, Fill Amount로 체력에 따라 보이는 양만 조절합니다.
///
/// [동작 방식]
/// - Fill 이미지의 Type을 Filled, Fill Method를 Horizontal, Origin을 Left로 두었습니다.
/// - fillAmount = 1 이면 이미지 전체가 보이고, 0.5면 왼쪽 절반만, 0이면 안 보입니다.
/// - 그래서 체력에 따라 SetFillAmount(현재체력/최대체력)만 호출하면 이미지가 줄어드는 것처럼 보입니다.
/// - 체력 로직이 생기면 그쪽에서 SetFillAmount( currentHealth / maxHealth ) 호출하면 됩니다.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    /// <summary> 0~1. 체력 비율 (0=빈칸, 1=가득). 체력 시스템에서 currentHealth/maxHealth 넣으면 됨. </summary>
    public void SetFillAmount(float amount)
    {
        if (fillImage != null)
            fillImage.fillAmount = Mathf.Clamp01(amount);
    }
}
