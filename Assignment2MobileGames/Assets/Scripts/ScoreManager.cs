using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager _instance;
    public static ScoreManager Instance {  get { return _instance; } }
    private const string _highScoreKey = "HighScore";
    private const string _topScoresKey = "TopScores";
    private int _currentScore;
    private int _highScore;
    public int CurrentScore { get { return _currentScore; } }
    public int HighScore { get { return _highScore; } }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddPoint()
    {
        _currentScore++;

        if (_currentScore > _highScore)
        {
            _highScore = _currentScore;
            PlayerPrefs.SetInt(_highScoreKey, _highScore);
        }
    }

    public void ResetScore()
    {
        _currentScore = 0;
    }

    public void SaveCurrentScore()
    {
        List<int> scores = GetTopScores();

        scores.Add(_currentScore);

        scores = scores
            .OrderByDescending(score => score)
            .Take(5)
            .ToList();

        PlayerPrefs.SetString(
            _topScoresKey,
            string.Join(",", scores));

        PlayerPrefs.Save();
    }

    public List<int> GetTopScores()
    {
        string data = PlayerPrefs.GetString(_topScoresKey, "");

        if (string.IsNullOrEmpty(data))
            return new List<int>();

        return data
            .Split(',')
            .Select(int.Parse)
            .OrderByDescending(score => score)
            .ToList();
    }

    private void Load()
    {
        _highScore = PlayerPrefs.GetInt(
            _highScoreKey,
            0);
    }
}
