using UnityEngine;

public class MovingPlatformData : MonoBehaviour
{
    public Vector3 lastPosition;
    public Vector3 platformDelta;

    void Start()
    {
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        platformDelta = transform.position - lastPosition;
        lastPosition = transform.position;
    }
}