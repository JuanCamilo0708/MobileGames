using System;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _startingCurrency = 50f;
    [SerializeField] private float _maxCurrency = 100f;
    [SerializeField] private float _regenerationRate = 5f;

    private float _currentCurrency;

    public int CurrentCurrency => Mathf.FloorToInt(_currentCurrency);
    public int MaxResources => Mathf.FloorToInt(_maxCurrency);

    public event Action<int> OnCurrencyChange;

    private void Awake()
    {
        _maxCurrency += ResourceProgress.Bonus(ResourceUpgrade.Capacity);
        _regenerationRate += ResourceProgress.Bonus(ResourceUpgrade.Regeneration);
        _currentCurrency = Mathf.Min(_maxCurrency,
            _startingCurrency + ResourceProgress.Bonus(ResourceUpgrade.Starting));
    }

    private void Start()
    {
        NotifyCurrencyChange();
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return;
        }
        RegenerateCurrency();
    }

    private void RegenerateCurrency()
    {
        if (_currentCurrency >= _maxCurrency)
        {
            return;
        }

        int previousCurrency = CurrentCurrency;
        _currentCurrency += _regenerationRate * Time.deltaTime;

        _currentCurrency = Mathf.Min(_currentCurrency, _maxCurrency);

        if (CurrentCurrency != previousCurrency)
        {
            NotifyCurrencyChange();
        }
    }

    public bool TrySpendCurrency(int amount)
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return false;
        }
        if (_currentCurrency < amount)
        {
            return false;
        }
        _currentCurrency -= amount;


        NotifyCurrencyChange();

        return true;

    }
    public void AddResources(int amount)
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return;
        }
        _currentCurrency = Mathf.Min(_currentCurrency + amount, _maxCurrency);

        NotifyCurrencyChange();

    }
    private void NotifyCurrencyChange()
    {
        OnCurrencyChange?.Invoke(CurrentCurrency);
    }
}
