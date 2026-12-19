using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] TroopSpawner _troopSpawner;
    private const int _laneCount = 3;
    public IEnumerator SpawnGroup(WaveSpawn group)
    {
        if (group.DelayBeforeGroup > 0f)
        {
            yield return new WaitForSeconds(group.DelayBeforeGroup);
        }

        Lane focusedLane = GetRandomLane();

        for (int i = 0; i < group.Quantity; i++)
        {
            Lane SelectedLane = SelectLane(group, i, focusedLane);
            _troopSpawner.SpawnTroop(group.TroopDefinition, SelectedLane, Team.Enemy);
            if (i < group.Quantity - 1)
            {
                yield return new WaitForSeconds(group.SpawnInterval);
            }
        }
    }

    private Lane SelectLane(WaveSpawn group, int index, Lane focudesLane)
    {
        switch (group.SpawnPattern)
        {
            case SpawnPattern.Random:
                return GetRandomLane();
            case SpawnPattern.Focused:
                return focudesLane;
            case SpawnPattern.Sqeuential:
                return (Lane)(index % _laneCount);
            case SpawnPattern.Fixed:
                return group.FixedLane;
            default:
                return GetRandomLane();
        }
    }
    private Lane GetRandomLane()
    {
        return (Lane)Random.Range(0, _laneCount);
    }
}
