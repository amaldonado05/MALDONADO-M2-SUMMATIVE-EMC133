using UnityEngine;
using System.Collections;

public class FinishLevel : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject startPanel;
    public GameObject gameUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(WinSequence(other.gameObject));
        }
    }

    IEnumerator WinSequence(GameObject player)
    {
        if (gameManager != null)
        {
            gameManager.ShowMessage("<color=green>YOU WIN!</color>");
        }

        yield return new WaitForSeconds(1.5f);

        // teleport player back to spawn
        CharacterController controller = player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.position = new Vector3(0f, 1f, 0f);

        if (controller != null)
            controller.enabled = true;

        Time.timeScale = 0f;

        if (gameUI != null)
            gameUI.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}