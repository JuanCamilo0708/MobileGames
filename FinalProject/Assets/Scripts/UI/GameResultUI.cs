using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameResultUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private GameObject _gameplayHUD;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private TMP_Text _victoryReward;
    [SerializeField] private TMP_Text _defeatReward;
    [SerializeField] private Button _victoryMenu;
    [SerializeField] private Button _defeatMenu;

    private void OnEnable()
    {
        _victoryMenu.onClick.AddListener(ReturnToMenu);
        _defeatMenu.onClick.AddListener(ReturnToMenu);
        _gameManager.OnGameStateChanged += Refresh;
        Refresh(_gameManager.CurrentState);
    }

    private void OnDisable()
    {
        _victoryMenu.onClick.RemoveListener(ReturnToMenu);
        _defeatMenu.onClick.RemoveListener(ReturnToMenu);
        _gameManager.OnGameStateChanged -= Refresh;
    }

    private void ReturnToMenu() => SceneManager.LoadScene("MainMenu");

    private void Refresh(GameState state)
    {
        _gameplayHUD.SetActive(state == GameState.Playing);
        _victoryPanel.SetActive(state == GameState.Victory);
        _defeatPanel.SetActive(state == GameState.Defeat);
        if (state != GameState.Victory && state != GameState.Defeat)
            return;

        var reward = state == GameState.Victory ? _victoryReward : _defeatReward;
        reward.text = $"+{_gameManager.BattleReward} coins     /     {ResourceProgress.Coins} total";
    }
}
