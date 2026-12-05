using TMPro;
using UnityEngine;

public class GameplayScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _highScoreText;

    private void Update()
    {
        _scoreText.text =ScoreManager.Instance.CurrentScore.ToString();

        _highScoreText.text =$"BEST \n{ScoreManager.Instance.HighScore}";
    }
}
