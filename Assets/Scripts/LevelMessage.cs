using UnityEngine;

public class LevelMessage : MonoBehaviour
{
    public GameManager gameManager;

    private string lastLevelShown = "";

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (gameManager == null) return;

        if (hit.collider.CompareTag("Level1Ground") && lastLevelShown != "Level 1")
        {
            lastLevelShown = "Level 1";
            gameManager.ShowMessage("Level 1");
        }

        if (hit.collider.CompareTag("Level2Ground") && lastLevelShown != "Level 2")
        {
            lastLevelShown = "Level 2";
            gameManager.ShowMessage("Level 2");
        }
    }
}