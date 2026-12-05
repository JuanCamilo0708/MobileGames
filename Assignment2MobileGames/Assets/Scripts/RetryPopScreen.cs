using System.Collections;
using UnityEngine;

public class RetryPopScreen : MonoBehaviour
{
    public void OnRetryClick()
    {
        ScreenController.Instance.OpenScreen("GamePlayScreen",GameManager.Instance.RestartGame, false);
    }

    public void OnMainMenuClick()
    {
        ScreenController.Instance.OpenScreen("MainMenu", GameManager.Instance.MainMenu);
    }
}
