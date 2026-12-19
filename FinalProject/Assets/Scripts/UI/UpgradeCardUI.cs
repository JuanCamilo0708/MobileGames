using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private ResourceUpgrade _type;
    [SerializeField] private TMP_Text _level;
    [SerializeField] private TMP_Text _current;
    [SerializeField] private TMP_Text _next;
    [SerializeField] private Button _purchase;
    [SerializeField] private TMP_Text _cost;
    [SerializeField] private Image[] _pips;
    [SerializeField] private Color _filled = new Color32(97, 233, 196, 255);
    [SerializeField] private Color _empty = new Color32(12, 23, 39, 255);

    public event Action Purchased;

    private void OnEnable() => _purchase.onClick.AddListener(Buy);
    private void OnDisable() => _purchase.onClick.RemoveListener(Buy);

    private void Buy()
    {
        if (ResourceProgress.TryBuy(_type))
            Purchased?.Invoke();
    }

    public void Refresh()
    {
        int level = ResourceProgress.Level(_type);
        int cost = ResourceProgress.Cost(_type);
        int bonus = ResourceProgress.Bonus(_type);
        bool full = level >= ResourceProgress.MaxLevel;
        string unit = _type == ResourceUpgrade.Regeneration ? " / sec" : "";
        _level.text = $"LV {level}/{ResourceProgress.MaxLevel}";
        _current.text = $"Bonus  +{bonus}{unit}";
        _next.text = full ? "" : $"Next  +{bonus + ResourceProgress.Step(_type)}{unit}";
        _cost.text = full ? "MAX LEVEL" : $"Upgrade   {cost} coins";
        _purchase.interactable = !full && ResourceProgress.Coins >= cost;
        for (int i = 0; i < _pips.Length; i++)
            _pips[i].color = i < level ? _filled : _empty;
    }
}
