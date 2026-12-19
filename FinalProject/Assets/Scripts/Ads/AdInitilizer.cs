using UnityEngine;
using UnityEngine.Advertisements;

public class AdInitilizer : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] private string _activeGameId = "";

    public void OnInitializationComplete()
    {
        Debug.Log("Worked");
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log("Didnt work" + message);
    }

    private void Awake()
    {
        Advertisement.Initialize(_activeGameId, false,this);
    }
}
