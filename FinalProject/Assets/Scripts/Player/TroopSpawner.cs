
using UnityEngine;

public class TroopSpawner : MonoBehaviour
{
    [Header("Mangers")]
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private LaneManager _laneManager;
    [SerializeField] private Transform _troopContainer;

    public bool DeployTroop(TroopDefinition definition, Lane lane)
    {
        return SpawnTroop(definition, lane, Team.Player);
    }

    public bool SpawnTroop(TroopDefinition definition, Lane lane, Team team)
    {
        if(!GameManager.Instance.IsPlaying)
        {
            return false;
        }
        if (definition == null || definition.Prefab == null)
        {
            return false;
        }
        Transform spawnPoint = _laneManager.GetSpawnPoint(lane, team);

        if (spawnPoint == null)
        {
            return false;
        }

        if (team == Team.Player)
        {
            if (!_resourceManager.TrySpendCurrency(definition.Cost))
            {
                return false;
            }
        }

        GameObject newTroop = Instantiate(definition.Prefab, spawnPoint.position, Quaternion.identity, _troopContainer);

        TroopController controller = newTroop.GetComponent<TroopController>();

        controller.Initialize(definition, team, lane, _laneManager);

        return true;
    }
}
