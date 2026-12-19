using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TroopDeploymentUI : MonoBehaviour
{
    [Serializable]
    private class TroopOption
    {
        public TroopDefinition Definition;
        public Button Button;
        public TMP_Text Label;
    }

    [SerializeField] private TroopSpawner _troopSpawner;
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private TroopOption[] _options;

    private TroopDefinition _selectedTroop;

    private void Awake()
    {
        foreach (TroopOption option in _options)
        {
            TroopDefinition troop = option.Definition;
            option.Label.text = $"{troop.Name}\n{troop.Cost}";
            option.Button.onClick.AddListener(() => SelectTroop(troop));
        }
    }

    private void OnEnable()
    {
        _resourceManager.OnCurrencyChange += Refresh;
        Refresh(_resourceManager.CurrentCurrency);
    }

    private void OnDisable()
    {
        _resourceManager.OnCurrencyChange -= Refresh;
    }

    private void Refresh(int currency)
    {
        foreach (TroopOption option in _options)
        {
            option.Button.interactable = currency >= option.Definition.Cost;
            option.Button.image.color = option.Definition == _selectedTroop? new Color(1f, 0.78f, 0.26f): Color.white;
        }
    }

    public void SelectTroop(TroopDefinition troop)
    {
        _selectedTroop = troop;
        Refresh(_resourceManager.CurrentCurrency);
    }

    public void DeployTop() => Deploy(Lane.Top);
    public void DeployMiddle() => Deploy(Lane.Middle);
    public void DeployBottom() => Deploy(Lane.Bottom);

    private void Deploy(Lane lane)
    {
        if (_selectedTroop != null)
            _troopSpawner.DeployTroop(_selectedTroop, lane);
    }
}
