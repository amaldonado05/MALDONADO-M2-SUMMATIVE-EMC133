using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public CharacterController controller;
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    public TMP_Text currentPositionText;
    public TMP_Text newPositionText;

    public Vector3 respawnPoint = new Vector3(0f, 1f, 0f);
    public float fallLimit = -3.5f;

    public GameManager gameManager;

    private Vector3 velocity;
    private bool isGrounded;
    private MovingPlatformData currentPlatform;

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        MovePlayer();
        Jump();
        ApplyGravity();
        CheckFall();
    }

    void LateUpdate()
    {
        if (currentPlatform != null && controller.isGrounded)
        {
            controller.Move(currentPlatform.platformDelta);
        }
    }

    void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 oldPosition = transform.position;

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        Vector3 newPosition = transform.position;

        if (currentPositionText != null)
            currentPositionText.text = "Current Pos: " + oldPosition.ToString("F2");

        if (newPositionText != null)
            newPositionText.text = "New Pos: " + newPosition.ToString("F2");
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || currentPlatform != null))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            currentPlatform = null;
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void CheckFall()
    {
        if (transform.position.y < fallLimit)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        controller.enabled = false;
        transform.position = respawnPoint;
        velocity = Vector3.zero;
        currentPlatform = null;
        controller.enabled = true;

        if (gameManager != null)
        {
            gameManager.ShowMessage("<color=red>YOU DIED!</color>");
        }
    }

    public void ResetVelocity()
    {
        velocity = Vector3.zero;
        currentPlatform = null;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        MovingPlatformData platform = hit.collider.GetComponent<MovingPlatformData>();

        if (platform != null && hit.normal.y > 0.5f)
        {
            currentPlatform = platform;
        }
        else if (hit.normal.y <= 0.5f)
        {
            currentPlatform = null;
        }
    }
}