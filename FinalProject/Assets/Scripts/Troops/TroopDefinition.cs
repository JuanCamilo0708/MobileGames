using UnityEngine;

[CreateAssetMenu(fileName = "TroopDefinition", menuName = "Scriptable Objects/TroopDefinition")]
public class TroopDefinition : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Sprite _icon;

    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _attackDamage = 10f;
    [SerializeField] private float _attackRange = 1f;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private int _cost = 0;
    [SerializeField] private GameObject _prefab;
    public string Name => _name;
    public Sprite Icon => _icon;
    public float MaxHealth => _maxHealth;
    public float AttackDamage => _attackDamage;
    public float AttackRange => _attackRange;
    public float AttackCooldown => _attackCooldown;
    public float MovementSpeed => _moveSpeed;
    public int Cost => _cost;
    public GameObject Prefab => _prefab;


}
