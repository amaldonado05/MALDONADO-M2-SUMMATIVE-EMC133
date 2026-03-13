using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject gameUI;
    public TMP_Text messageText;

    public bool gameStarted = false;

    void Start()
    {
        Time.timeScale = 0f;
        gameStarted = false;

        if (gameUI != null)
            gameUI.SetActive(false);

        if (messageText != null)
            messageText.text = "";
    }

    public void StartGame()
    {
        if (startPanel != null)
            startPanel.SetActive(false);

        if (gameUI != null)
            gameUI.SetActive(true);

        Time.timeScale = 1f;
        gameStarted = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
            CancelInvoke(nameof(ClearMessage));
            Invoke(nameof(ClearMessage), 1.5f);
        }
    }

    void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }
}