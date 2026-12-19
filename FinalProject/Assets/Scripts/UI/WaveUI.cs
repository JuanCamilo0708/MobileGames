using TMPro;
using UnityEngine;

public class WaveUI : MonoBehaviour
{
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private TMP_Text _waveText;
    [SerializeField] private TMP_Text _timerText;

    private int _lastSecond = -1;

    private void OnEnable()
    {
        _waveManager.OnWaveStateChanged += Refresh;
        _waveManager.OnCountdownChanged += ShowCountdown;
        Refresh(_waveManager.CurrentState);
    }

    private void OnDisable()
    {
        _waveManager.OnWaveStateChanged -= Refresh;
        _waveManager.OnCountdownChanged -= ShowCountdown;
    }

    private void Refresh(WaveState state)
    {
        _waveText.text = $"WAVE {_waveManager.CurrentWaveNumber} / {_waveManager.TotalWaves}";
        if (state == WaveState.Waiting)
        {
            _lastSecond = -1;
            ShowCountdown(_waveManager.RemainingTime);
            return;
        }

        _timerText.text = state == WaveState.Spawning ? "Spawning" : "All waves deployed";
    }

    private void ShowCountdown(float remaining)
    {
        int seconds = Mathf.CeilToInt(remaining);
        if (seconds == _lastSecond)
        {
            return;
        }

        _lastSecond = seconds;
        _timerText.SetText("Starts in {0}s", seconds);
    }
}
