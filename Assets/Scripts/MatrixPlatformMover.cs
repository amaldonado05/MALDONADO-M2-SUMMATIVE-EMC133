using UnityEngine;

public class MatrixPlatformMover : MonoBehaviour
{
    public Vector3 startPoint;
    public Vector3 movementOffset = new Vector3(3, 0, 0);
    public float speed = 1f;

    void Start()
    {
        startPoint = transform.position;
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;

        Vector3 translatedPosition = startPoint + movementOffset * t;

        Matrix4x4 translationMatrix = Matrix4x4.Translate(translatedPosition);
        Vector4 newPosition = translationMatrix * new Vector4(0, 0, 0, 1);

        transform.position = new Vector3(newPosition.x, newPosition.y, newPosition.z);
    }
}