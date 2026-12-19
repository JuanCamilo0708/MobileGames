using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private WaveDefinition[] _waves;
    [SerializeField] private bool _startAutomatic = true;

    private int _currentWaveIndex = -1;
    private float _remainingTime;

    private Coroutine _waveRutine;
    private WaveState _currentState = WaveState.Waiting;
    public int CurrentWaveNumber => _currentWaveIndex + 1;
    public int TotalWaves => _waves == null ? 0 : _waves.Length;
    public WaveState CurrentState => _currentState;
    public float RemainingTime => _remainingTime;
    public bool AllWavesSpawned => CurrentState == WaveState.Completed;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveCompleted;
    public event Action<float> OnCountdownChanged;
    public event Action<WaveState> OnWaveStateChanged;
    public event Action OnAllWavesCompleted;

    private void Start()
    {
        if (_startAutomatic)
        {
            StartWaves();
        }
    }
    public void StartWaves()
    {
        if(_waveRutine != null || AllWavesSpawned)
        {
            return;
        }

        _waveRutine = StartCoroutine(RunWaves());
    }
    private IEnumerator RunWaves()
    {
        yield return null;

        for(int i = _currentWaveIndex + 1; i <_waves.Length; i++)
        {
            WaveDefinition wave = _waves[i];
            if(wave == null)
            {
                continue;
            }
            _currentWaveIndex = i;
            SetState(WaveState.Waiting);
            yield return PreparationCountdown(wave.PreparationTime);
            SetState(WaveState.Spawning);

            OnWaveStarted?.Invoke(CurrentWaveNumber);
            if(wave.SpawnGroups != null)
            {
                foreach (WaveSpawn group in wave.SpawnGroups)
                {
                    yield return _enemySpawner.SpawnGroup(group);
                }
            }
            OnWaveCompleted?.Invoke(CurrentWaveNumber);
        }
        _waveRutine = null;
        SetState(WaveState.Completed);
        OnAllWavesCompleted?.Invoke();
    }

    private IEnumerator PreparationCountdown(float duration)
    {
        _remainingTime = Math.Max(0,duration);
        OnCountdownChanged?.Invoke(_remainingTime);
        while(_remainingTime > 0f)
        {
            yield return null;
            _remainingTime = Mathf.Max(0, _remainingTime - Time.deltaTime);
            OnCountdownChanged?.Invoke(_remainingTime);
        }
    }
    private void SetState(WaveState newState)
    {
        _currentState = newState;

        OnWaveStateChanged?.Invoke(newState);
    }
    public void StopWaves()
    {
        if (_waveRutine == null)
        {
            return;
        }

        StopCoroutine(_waveRutine);

        _waveRutine = null;
        _remainingTime = 0f;
        SetState(WaveState.Waiting);
        OnCountdownChanged?.Invoke(_remainingTime);
    }
}

