using UnityEngine;

public class PlayerConnector : MonoBehaviour
{
    [SerializeField] private PlayerInputController playerInputController;
    [SerializeField] private PlayerMoveController playerMoveController;

    void Start()
    {
        playerInputController.OnMove+=playerMoveController.SetXVelocity;
    }

    void OnDestroy()
    {
        playerInputController.OnMove-=playerMoveController.SetXVelocity;
    }

}
