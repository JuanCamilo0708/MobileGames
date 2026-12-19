using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaseHealthUI : MonoBehaviour
{
    [SerializeField] private BaseController _baseController;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private TMP_Text _healthText;

    private void OnEnable()
    {
        _baseController.OnHealthChanged += Refresh;
        Refresh(_baseController.CurrentHealth, _baseController.MaxHealth);
    }

    private void Start()
    {
        Refresh(_baseController.CurrentHealth, _baseController.MaxHealth);
    }

    private void OnDisable()
    {
        _baseController.OnHealthChanged -= Refresh;
    }

    private void Refresh(float health, float maxHealth)
    {
        _healthSlider.maxValue = maxHealth;
        _healthSlider.SetValueWithoutNotify(health);
        _healthText.text = $"{_baseController.Team}   {Mathf.CeilToInt(health)} / {maxHealth}";
    }
}
