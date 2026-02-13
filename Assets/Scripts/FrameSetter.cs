using UnityEngine;


public class FrameSetter : MonoBehaviour
{

    [SerializeField] private int frameRate;

    void Awake()
    {
        Application.targetFrameRate = frameRate;
    }
}
