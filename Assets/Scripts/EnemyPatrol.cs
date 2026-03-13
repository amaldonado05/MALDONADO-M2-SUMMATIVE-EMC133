using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float patrolDistance = 3f;
    public float patrolSpeed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * patrolSpeed) * patrolDistance;

        transform.position = new Vector3(
            startPosition.x + movement,
            startPosition.y,
            startPosition.z
        );
    }
}