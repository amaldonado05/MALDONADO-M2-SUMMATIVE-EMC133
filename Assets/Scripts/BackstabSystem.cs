using UnityEngine;

public class BackstabSystem : MonoBehaviour
{
    public Transform enemy;
    public float attackRange = 2f;
    public GameManager gameManager;

    void Update()
    {
        if (gameManager == null || !gameManager.gameStarted) return;

        if (Input.GetMouseButtonDown(0))
        {
            TryBackstab();
        }
    }

    void TryBackstab()
    {
        if (enemy == null || gameManager == null) return;

        float distance = Vector3.Distance(transform.position, enemy.position);

        if (distance > attackRange)
        {
            gameManager.ShowMessage("Attack Failed");
            return;
        }

        Vector3 toEnemy = (enemy.position - transform.position).normalized;
        Vector3 enemyForward = enemy.forward;

        float dot = Vector3.Dot(enemyForward, toEnemy);

        if (dot < -0.5f)
        {
            gameManager.ShowMessage("Backstab Successful");
            enemy.gameObject.SetActive(false);
        }
        else
        {
            gameManager.ShowMessage("Attack Failed");
        }
    }
}