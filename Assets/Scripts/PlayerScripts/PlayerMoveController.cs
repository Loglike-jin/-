using UnityEngine;

public class PlayerMoveController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private float speed;

    public void SetXVelocity(float newXVelocity)
    {
        rb2D.linearVelocityX = newXVelocity*speed;
    }
}
