using UnityEngine;
using UnityEngine.Advertisements;

public class RewardedAd : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    private static RewardedAd Instance;
    [SerializeField] private string _adId;
    private bool _adLoaded = false;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Advertisement.Load(_adId, this);
    }
    public void ShowAd()
    {
        if(Instance._adLoaded)
        {
            Advertisement.Show(Instance._adId, Instance);
            Advertisement.Load(Instance._adId, Instance);
        }
    }
    public void OnUnityAdsAdLoaded(string placementId)
    {
        
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        throw new System.NotImplementedException();
    }

    
}
