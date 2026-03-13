using UnityEngine;

public class KnifeStab : MonoBehaviour
{
    public float stabSpeed = 10f;
    public float stabAngle = 60f;

    private Quaternion startRotation;
    private Quaternion stabRotation;
    private bool isStabbing = false;
    private float stabProgress = 0f;

    void Start()
    {
        startRotation = transform.localRotation;
        stabRotation = startRotation * Quaternion.Euler(stabAngle, 0f, 0f);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isStabbing)
        {
            isStabbing = true;
            stabProgress = 0f;
        }

        if (isStabbing)
        {
            stabProgress += Time.deltaTime * stabSpeed;

            if (stabProgress <= 0.5f)
            {
                transform.localRotation = Quaternion.Slerp(startRotation, stabRotation, stabProgress * 2f);
            }
            else if (stabProgress <= 1f)
            {
                transform.localRotation = Quaternion.Slerp(stabRotation, startRotation, (stabProgress - 0.5f) * 2f);
            }
            else
            {
                transform.localRotation = startRotation;
                isStabbing = false;
            }
        }
    }
}