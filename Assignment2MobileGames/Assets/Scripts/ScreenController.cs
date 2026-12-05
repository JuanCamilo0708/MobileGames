using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ScreenController : MonoBehaviour
{
    [SerializeField] private GameObject _inputBloker;
    [SerializeField] private List<GameObject> _screens = new();
    [SerializeField] private float _transitionDuration = 1f;
    [SerializeField] private string _initialScreenName = "";

    private GameObject _currentScreen;
    private Coroutine _transitionCoroutine;

    private static ScreenController _instance;
    public static ScreenController Instance => _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;

            foreach (GameObject screen in _screens)
            {
                bool isInitialScreen = screen.name == _initialScreenName;

                screen.SetActive(isInitialScreen);

                if (isInitialScreen)
                {
                    _currentScreen = screen;
                }
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OpenScreen(string screenName, Action onCompleted = null, bool animate = true)
    {
        Debug.Log($"Opening {screenName}");
        GameObject targetScreen = null;

        foreach (GameObject screen in _screens)
        {
            if (screen.name == screenName)
            {
                targetScreen = screen;
                break;
            }
        }

        if (targetScreen == null)
        {
            Debug.LogWarning($"Screen '{screenName}' was not found.");
            return;
        }

        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
        }

        _transitionCoroutine = StartCoroutine(ChangeScreen(targetScreen, onCompleted, animate));
    }

    private IEnumerator ChangeScreen(GameObject nextScreen,System.Action onCompleted,bool animate)
    {
        _inputBloker.SetActive(true);

        if (_currentScreen != null &&
            _currentScreen != nextScreen)
        {
            if (animate)
                yield return CloseScreenRoutine(_currentScreen);
            else
                _currentScreen.SetActive(false);
        }

        if (animate)
        {
            yield return OpenScreenRoutine(nextScreen);
        }
        else
            nextScreen.SetActive(true);

        _currentScreen = nextScreen;

        _inputBloker.SetActive(false);
        onCompleted?.Invoke();
    }

    private IEnumerator OpenScreenRoutine(GameObject screen)
    {
        RectTransform rectTransform = screen.GetComponent<RectTransform>();

        rectTransform.anchoredPosition = new Vector2(-Screen.width,rectTransform.anchoredPosition.y);

        screen.SetActive(true);

        Tween tween = rectTransform.DOAnchorPosX(0f, _transitionDuration).SetEase(Ease.OutBack);

        yield return tween.WaitForCompletion();

        tween.Kill();
    }

    private IEnumerator CloseScreenRoutine(GameObject screen)
    {
        RectTransform rectTransform = screen.GetComponent<RectTransform>();

        Tween tween = rectTransform.DOAnchorPosX(-Screen.width, _transitionDuration).SetEase(Ease.OutBack);

        yield return tween.WaitForCompletion();

        tween.Kill();
        rectTransform.anchoredPosition = Vector2.zero;
        screen.SetActive(false);
    }

    public string CurrentScreenName =>
        _currentScreen != null ? _currentScreen.name : string.Empty;
}