using System.Collections;
using UnityEngine;

public enum GameState
{
    Playing,
    MainMenu,
    GameOver,
    Die
}


public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance { get { return _instance; } }
    [SerializeField] private Bird _bird;
    [SerializeField] private SpikesManager _spikeManager;
    [SerializeField] private GameState _gameState = GameState.MainMenu;

    public GameState GameState { get { return _gameState; } }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        MainMenu();
    }
    public void RestartGame()
    {
        _bird.gameObject.SetActive(true);
        _bird.ResetBird();
        ScoreManager.Instance.ResetScore();
        _spikeManager.ResetSpikes();
        _gameState = GameState.Playing;
    }
    public void MainMenu()
    {
        _spikeManager.ResetSpikes();
        _gameState = GameState.MainMenu;
        Rigidbody2D birdRb = _bird.GetComponent<Rigidbody2D>();
        birdRb.gravityScale = 0;
        _bird.gameObject.transform.position = Vector3.zero;
        _bird.gameObject.SetActive(true);
    }
    public void PlayerDied()
    {
        _gameState = GameState.Die;
        ScoreManager.Instance.SaveCurrentScore();
        StartCoroutine(GameOverRoutine());
    }
    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        _gameState = GameState.GameOver;
        ScreenController.Instance.OpenScreen("RetryPopup",null, true);
        _bird.gameObject.SetActive(false);

    }


}
