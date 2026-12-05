using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class HighScoreScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text[] scoreTexts;

    private void OnEnable()
    {
        if (ScoreManager.Instance != null)
            Refresh();
    }

    private void Refresh()
    {
        List<int> scores = ScoreManager.Instance.GetTopScores();
        for (int i = 0; i < scoreTexts.Length; i++)
        {
            if (i < scores.Count)
            {
                scoreTexts[i].text = $"{i + 1}. {scores[i]}";
            }
            else
            {
                scoreTexts[i].text = $"{i + 1}. ---";
            }
        }
    }
    public void OnBackClick()
    {
        ScreenController.Instance.OpenScreen("MainMenu");
    }
}
