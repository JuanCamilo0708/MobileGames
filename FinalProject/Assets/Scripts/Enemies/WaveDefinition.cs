using UnityEngine;

[CreateAssetMenu(fileName = "WaveDefinition", menuName = "Scriptable Objects/WaveDefinition")]
public class WaveDefinition : ScriptableObject
{
    [SerializeField] private string _waveName;
    [SerializeField] float _preparationTime;
    [SerializeField] WaveSpawn[] _spawnGroups;

    public string WaveName => _waveName;
    public float PreparationTime => _preparationTime;
    public WaveSpawn[] SpawnGroups => _spawnGroups;
}
