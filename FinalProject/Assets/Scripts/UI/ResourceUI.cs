using TMPro;
using UnityEngine;

public class ResourceUI : MonoBehaviour
{
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private TMP_Text _resourceText;

    private void OnEnable()
    {
        _resourceManager.OnCurrencyChange += Refresh;
        Refresh(_resourceManager.CurrentCurrency);
    }

    private void OnDisable()
    {
        _resourceManager.OnCurrencyChange -= Refresh;
    }

    private void Refresh(int amount)
    {
        _resourceText.SetText("RESOURCES\n{0} / {1}", amount, _resourceManager.MaxResources);
    }
}
