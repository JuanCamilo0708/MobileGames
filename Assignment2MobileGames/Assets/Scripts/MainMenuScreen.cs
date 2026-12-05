using UnityEngine;

public class MainMenuScreen : MonoBehaviour
{
    public void StartGame()
    {
        ScreenController.Instance.OpenScreen("GamePlayScreen",GameManager.Instance.RestartGame,false);
    }

    public void HighScores()
    {
        ScreenController.Instance.OpenScreen("HighScoresScreen");
    }
}
