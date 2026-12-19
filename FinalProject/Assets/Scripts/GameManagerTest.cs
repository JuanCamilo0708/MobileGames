using UnityEngine;

public class GameManagerTest : MonoBehaviour
{
    [SerializeField] private BaseController playerBase;
    [SerializeField] private BaseController enemyBase;

    [SerializeField] private float testDamage = 100f;

    [ContextMenu("Damage Player Base")]
    private void DamagePlayerBase()
    {
        if (!Application.isPlaying ||
            !GameManager.Instance.IsPlaying)
            return;

        playerBase.TakeDamage(testDamage);
    }

    [ContextMenu("Damage Enemy Base")]
    private void DamageEnemyBase()
    {
        if (!Application.isPlaying ||
            !GameManager.Instance.IsPlaying)
            return;

        enemyBase.TakeDamage(testDamage);
    }

    [ContextMenu("Restart Match")]
    private void RestartMatch()
    {
        if (!Application.isPlaying)
            return;

        GameManager.Instance.RestartGame();
    }
}

