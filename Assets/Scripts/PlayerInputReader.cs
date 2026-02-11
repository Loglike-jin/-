using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 새 Input System(InputSystem_Actions)에서 이동/점프 입력만 읽어서 캐릭터에 전달.
/// Player 오브젝트에 넣고, Inspector에서 Input System_Actions 에셋을 할당하세요.
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private float _moveX;
    private bool _jumpPressedThisFrame;

    /// <summary> 횡스크롤용 좌우 입력 (-1 ~ 1) </summary>
    public float MoveX => _moveX;

    /// <summary> 이번 프레임에 점프 버튼을 눌렀으면 true (한 번 읽으면 초기화) </summary>
    public bool ConsumeJumpPressed()
    {
        var v = _jumpPressedThisFrame;
        _jumpPressedThisFrame = false;
        return v;
    }

    private void Awake()
    {
        if (inputActions == null) return;

        var playerMap = inputActions.FindActionMap("Player");
        if (playerMap != null)
        {
            _moveAction = playerMap.FindAction("Move");
            _jumpAction = playerMap.FindAction("Jump");
            _moveAction?.Enable();
            _jumpAction?.Enable();
        }
    }

    private void OnDestroy()
    {
        _moveAction?.Disable();
        _jumpAction?.Disable();
    }

    private void Update()
    {
        if (_moveAction != null)
        {
            var v = _moveAction.ReadValue<Vector2>();
            _moveX = v.x;
        }

        if (_jumpAction != null && _jumpAction.WasPressedThisFrame())
            _jumpPressedThisFrame = true;
    }
}
