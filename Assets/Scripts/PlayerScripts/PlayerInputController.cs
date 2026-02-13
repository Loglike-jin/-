using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public event Action<float> OnMove;
    public void Move(InputAction.CallbackContext callbackContext)
    {
        var dir = callbackContext.ReadValue<float>();
        OnMove?.Invoke(dir);
    }
    public void Jump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            print("start");
        }
        else if (callbackContext.canceled)
        {
            print("end");
        }
    }
}
