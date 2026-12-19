using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _wallet;
    [SerializeField] private TMP_Text _earnings;
    [SerializeField] private Button _play;
    [SerializeField] private UpgradeCardUI[] _cards;

    private void OnEnable()
    {
        _play.onClick.AddListener(Play);
        foreach (var card in _cards)
            card.Purchased += Refresh;

        _earnings.text = $"Victory   +{ResourceProgress.WinCoins} coins     /     Defeat   +{ResourceProgress.LossCoins} coins";
        Refresh();
    }

    private void OnDisable()
    {
        _play.onClick.RemoveListener(Play);
        foreach (var card in _cards)
            card.Purchased -= Refresh;
    }

    private void Refresh()
    {
        _wallet.text = $"{ResourceProgress.Coins} COINS";
        foreach (var card in _cards)
            card.Refresh();
    }

    private void Play() => SceneManager.LoadScene("BattleField");
}
