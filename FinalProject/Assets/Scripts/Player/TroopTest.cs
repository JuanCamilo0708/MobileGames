
using UnityEngine;

public class TroopSpawnerTest : MonoBehaviour
{
    [SerializeField] private TroopSpawner troopSpawner;
    [SerializeField] private TroopDefinition testTroop;
    [SerializeField] private Lane testLane;

    [ContextMenu("Spawn Player Troop")]
    private void SpawnPlayerTroop()
    {
        if (!Application.isPlaying)
            return;

        troopSpawner.SpawnTroop(
            testTroop,
            testLane,
            Team.Player
        );
    }

    [ContextMenu("Spawn Enemy Troop")]
    private void SpawnEnemyTroop()
    {
        if (!Application.isPlaying)
            return;

        troopSpawner.SpawnTroop(
            testTroop,
            testLane,
            Team.Enemy
        );
    }
}
