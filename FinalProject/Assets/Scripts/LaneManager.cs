using System.Collections.Generic;
using UnityEngine;

public class LaneManager : MonoBehaviour
{
    [SerializeField] private Transform[] _playerSpawnpoints = new Transform[3];
    [SerializeField] private Transform[] _enemySpawnpoints = new Transform[3];
    [SerializeField] private BaseController _playerBase;
    [SerializeField] private BaseController _enemyBase;
    [SerializeField] private readonly List<TroopController>[] _laneTroops =
    {
        new List<TroopController>(),
        new List<TroopController>(),
        new List<TroopController>()
    };
    public Transform GetSpawnPoint(Lane lane, Team team)
    {
        int index = (int)lane;

        if (index < 0 || index >= _playerSpawnpoints.Length)
        {
            return null;
        }
        Transform spawnpoint = team == Team.Player ? _playerSpawnpoints[index] : _enemySpawnpoints[index];


        return spawnpoint;
    }

    public void RegisterTroop(TroopController troop)
    {
        List<TroopController> troops = _laneTroops[(int)troop.Lane];

        if (!troops.Contains(troop))
        {
            troops.Add(troop);
        }
    }
    public void UnregisterTroop(TroopController troop)
    {
        _laneTroops[(int) troop.Lane].Remove(troop);
    }

    public TroopController GetClosestEnemy(
        TroopController requester)
    {
        TroopController closestEnemy = null;

        float closestDistance = float.MaxValue;

        foreach (TroopController troop
            in _laneTroops[(int)requester.Lane])
        {
            if (troop == null ||
                troop.Team == requester.Team ||
                troop.IsDead)
            {
                continue;
            }

            float distance = Mathf.Abs(
                troop.transform.position.x -
                requester.transform.position.x
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = troop;
            }
        }

        return closestEnemy;
    }
    public BaseController GetOpposingBase(Team team)
    {
        return team == Team.Player ? _enemyBase : _playerBase;
    }
}
