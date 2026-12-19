using System;
using UnityEngine;

public class BaseController : MonoBehaviour
{
    [SerializeField] Team _team;

    [SerializeField] private float _maxHealth = 500.0f;

    [SerializeField] private float _currentHealth;
    private bool _isDestroyed;

    public Team Team => _team;
    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;

    public float HealthPercentage => _currentHealth / _maxHealth;
    public bool IsDestroyed => _isDestroyed;

    public event Action<float, float> OnHealthChanged;
    public event Action<Team> OnBaseDestroyed;
    private void Awake()
    {
        _currentHealth = _maxHealth;
        _isDestroyed = false;
    }

    public void TakeDamage(float damage)
    {
        if(_isDestroyed || damage < 0)
        {
            return;
        }

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        if (CurrentHealth <= 0f)
        {
            DestroyBase();
        }
    }
    private void DestroyBase()
    {
        if( _isDestroyed )
        {
            return;
        }
        _isDestroyed = true;
        OnBaseDestroyed?.Invoke(_team);
    }
}
