using UnityEngine;

/// <summary>
/// 2D 횡스크롤(사이드뷰) 캐릭터: 좌우 이동 + 점프.
/// Rigidbody2D, Collider2D 필요. 바닥/플랫폼에는 Collider2D를 넣고, 바닥은 태그 "Ground" 권장.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class SimpleCharacterController : MonoBehaviour
{
    [Header("이동")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("점프")]
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private int maxJumpCount = 2;
    [Tooltip("바닥으로 인식할 레이어 (비워두면 모든 콜라이더)")]
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("바닥 감지")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    
    [Header("디버그")]
    [SerializeField] private bool showDebugInfo = true;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private PlayerInputReader _inputReader;
    private float _moveInput;
    private bool _isGrounded;
    private bool _wasGroundedLastFrame;
    private int _jumpCountLeft;
    private Collider2D _groundCollider; // 감지된 바닥 콜라이더

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _inputReader = GetComponent<PlayerInputReader>();

        if (groundCheck == null)
        {
            var go = new GameObject("GroundCheck");
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(0f, -0.6f, 0f);
            groundCheck = go.transform;
        }
    }

    private void Update()
    {
        if (_inputReader != null)
            _moveInput = _inputReader.MoveX;
        else
            _moveInput = Input.GetAxisRaw("Horizontal");

        if (_moveInput > 0f)
            _spriteRenderer.flipX = false;
        else if (_moveInput < 0f)
            _spriteRenderer.flipX = true;

        var doJump = _inputReader != null ? _inputReader.ConsumeJumpPressed() : Input.GetButtonDown("Jump");
        if (doJump)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[점프 시도] 점프 카운트: {_jumpCountLeft}/{maxJumpCount}, 바닥 감지: {_isGrounded}, 수직 속도: {_rb.linearVelocity.y:F2}");
            }
            
            if (_jumpCountLeft > 0)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
                _jumpCountLeft--;
                if (showDebugInfo)
                {
                    Debug.Log($"[점프 성공] 남은 점프: {_jumpCountLeft}/{maxJumpCount}");
                }
            }
            else
            {
                if (showDebugInfo)
                {
                    Debug.LogWarning($"[점프 실패] 점프 카운트 부족! 남은 점프: {_jumpCountLeft}/{maxJumpCount}");
                }
            }
        }
    }

    private void FixedUpdate()
    {
        // 물리 업데이트와 동기화하여 바닥 감지 수행
        CheckGround();
        
        // 이동 처리
        _rb.linearVelocity = new Vector2(_moveInput * moveSpeed, _rb.linearVelocity.y);
    }
    
    private void CheckGround()
    {
        // 이전 프레임의 바닥 상태 저장
        _wasGroundedLastFrame = _isGrounded;
        
        // 바닥 감지: 캐릭터가 실제로 바닥에 닿았는지 확인
        _groundCollider = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // Player 자신의 콜라이더는 제외
        bool detectedGround = false;
        if (_groundCollider != null)
        {
            // 감지된 콜라이더가 이 오브젝트나 그 자식이 아닌지 확인
            if (_groundCollider.transform != transform && !_groundCollider.transform.IsChildOf(transform))
            {
                detectedGround = true;
            }
            else if (showDebugInfo)
            {
                Debug.LogWarning($"[바닥 감지 무시] Player 자신의 콜라이더 감지됨: {_groundCollider.name}");
            }
        }
        
        // 수직 속도 체크: 점프 중이 아닐 때만 바닥으로 인정
        if (detectedGround)
        {
            // 수직 속도가 위로 향하고 있으면 바닥에 닿지 않은 것으로 간주 (점프 중)
            if (_rb.linearVelocity.y > 0.5f)
            {
                _isGrounded = false;
                if (showDebugInfo && _wasGroundedLastFrame)
                {
                    Debug.Log($"[바닥 감지 무시] 수직 속도가 양수 ({_rb.linearVelocity.y:F2}) - 점프 중으로 판단");
                }
            }
            // 수직 속도가 작거나 음수면 바닥으로 인정 (떨어지고 있거나 정지 상태)
            else
            {
                _isGrounded = true;
                
                // 바닥에 착지했을 때 즉시 점프 카운트 리셋
                if (!_wasGroundedLastFrame)
                {
                    _jumpCountLeft = maxJumpCount;
                    if (showDebugInfo)
                    {
                        Debug.Log($"[바닥 착지] 점프 카운트 리셋: {maxJumpCount}, 감지된 콜라이더: {(_groundCollider != null ? _groundCollider.name : "없음")}, 수직 속도: {_rb.linearVelocity.y:F2}");
                    }
                }
            }
        }
        else
        {
            _isGrounded = false;
            
            // 공중으로 떠날 때 로그
            if (_wasGroundedLastFrame && showDebugInfo)
            {
                Debug.Log($"[공중으로] 점프 카운트: {_jumpCountLeft}/{maxJumpCount}, 수직 속도: {_rb.linearVelocity.y:F2}");
            }
        }
    }
    
    // Scene 뷰에서 바닥 감지 영역 시각화
    private void OnDrawGizmos()
    {
        if (groundCheck == null) return;
        
        // 바닥 감지 영역 그리기
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        
        // 감지된 콜라이더 표시
        if (_groundCollider != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(_groundCollider.bounds.center, _groundCollider.bounds.size);
        }
        
        // 디버그 정보 표시
        if (showDebugInfo && Application.isPlaying)
        {
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * 1.5f,
                $"바닥: {_isGrounded}\n점프: {_jumpCountLeft}/{maxJumpCount}\n속도Y: {_rb.linearVelocity.y:F2}"
            );
            #endif
        }
    }
}
