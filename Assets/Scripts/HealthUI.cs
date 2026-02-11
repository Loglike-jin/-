using UnityEngine;

/// <summary>
/// 체력바 UI 컴포넌트. Animator를 사용하여 체력에 따라 21프레임 애니메이션의 시간을 조절합니다.
/// 체력 100% = 프레임 0, 체력 0% = 프레임 20.
/// </summary>
[RequireComponent(typeof(UnityEngine.UI.Image))]
public class HealthUI : MonoBehaviour
{
    [SerializeField] private Animator animator;
    
    private const int FrameCount = 21;
    
    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }
    
    /// <summary>
    /// 체력을 0~1 범위로 설정합니다 (0 = 빈칸, 1 = 가득).
    /// </summary>
    public void SetHealth(float healthNormalized)
    {
        if (animator == null) return;
        
        // 0~1을 0~20 프레임으로 변환
        float normalizedTime = Mathf.Clamp01(1f - healthNormalized); // 1 = 가득(프레임0), 0 = 빈칸(프레임20)
        
        // Animator의 시간을 직접 설정
        if (animator.runtimeAnimatorController != null)
        {
            animator.Play("HealthBar", 0, normalizedTime);
        }
    }
    
    /// <summary>
    /// 현재 체력과 최대 체력으로 설정합니다.
    /// </summary>
    public void SetHealth(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0f) return;
        SetHealth(currentHealth / maxHealth);
    }
}
