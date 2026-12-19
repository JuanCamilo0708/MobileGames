using System;
using UnityEngine;
[Serializable]
public class WaveSpawn
{
    [SerializeField] private TroopDefinition _troopDefinition;
    [SerializeField] int _quantity = 3;
    [SerializeField] private float _spawnInterval;
    [SerializeField] private float _delayBeforeGroup;
    [SerializeField] private SpawnPattern _spawnPattern;
    [SerializeField] private Lane _fixedLane;

    public TroopDefinition TroopDefinition => _troopDefinition;
    public int Quantity => _quantity;
    public float SpawnInterval => _spawnInterval;
    public float DelayBeforeGroup => _delayBeforeGroup;
    public SpawnPattern SpawnPattern => _spawnPattern;
    public Lane FixedLane => _fixedLane;

}
