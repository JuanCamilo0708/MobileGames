using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    [SerializeField] private BaseController _playerBase;
    [SerializeField] private BaseController _enemyBase;

    [SerializeField] private WaveManager _waveManager;

    private GameState _currentState = GameState.Playing;
    public GameState CurrentState => _currentState;
    public int BattleReward { get; private set; }
    public bool IsPlaying => _currentState == GameState.Playing;
    public event Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void OnEnable()
    {
        if(_instance != this)
        {
            return;
        }
        _playerBase.OnBaseDestroyed += HandleBaseDestroyed;
        _enemyBase.OnBaseDestroyed += HandleBaseDestroyed;
    }
    private void OnDisable()
    {
        if(_playerBase != null)
        {
            _playerBase.OnBaseDestroyed -= HandleBaseDestroyed;
        }
        if (_enemyBase != null)
        {
            _enemyBase.OnBaseDestroyed -= HandleBaseDestroyed;
        }
    }
    private void HandleBaseDestroyed(Team destroyedTeam)
    {
        if(!IsPlaying)
        {
            return;
        }
        if(destroyedTeam == Team.Player)
        {
            EndGame(GameState.Defeat);
        }
        else
        {
            EndGame(GameState.Victory);
        }
    }
    private void EndGame(GameState state)
    {
        if (!IsPlaying)
        {
            return;
        }
        _currentState = state;
        BattleReward = ResourceProgress.AwardBattle(state == GameState.Victory);
        if(_waveManager != null)
        {
            _waveManager.StopWaves();
        }
        OnGameStateChanged?.Invoke(_currentState);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if(_instance == this)
        {
            _instance = null;
        }
    }
}
