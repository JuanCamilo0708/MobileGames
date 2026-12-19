using UnityEngine;

public class TroopController : MonoBehaviour
{

    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Color _playerColor = Color.blue;
    [SerializeField] private Color _enemyColor = Color.red;

    [SerializeField] private TroopState _currentState;

    [SerializeField] private float _currentHealth;

    private TroopDefinition _troopDefinition;
    private LaneManager _laneManager;

    private Team _team;
    private Lane _lane;

    private float _attackTimer;

    private bool _isInitialized;
    private TroopFeedback _feedback;

    private TroopController _currentTarget;
    private BaseController _targetBase;
    public TroopDefinition Definition => _troopDefinition;
    public Team Team => _team;
    public Lane Lane => _lane;
    public TroopState CurrentState => _currentState;
    public float CurrentHealth => _currentHealth;
    public bool IsDead => _currentState == TroopState.Dead;

    public void Initialize(TroopDefinition troop, Team team, Lane lane, LaneManager laneManager)
    {
        _troopDefinition = troop;
        _team = team;
        _lane = lane;
        _laneManager = laneManager;

        _currentHealth = troop.MaxHealth;
        _currentState = TroopState.Moving;
        _attackTimer = 0f;
        _targetBase = _laneManager.GetOpposingBase(_team);
        gameObject.name = troop.Name;
        _isInitialized = true;
        laneManager.RegisterTroop(this);
        SetupVisuals();
        if (_spriteRenderer != null)
        {
            _feedback = gameObject.AddComponent<TroopFeedback>();
            _feedback.Initialize(_spriteRenderer, team);
        }

    }

    private void Update()
    {
        if (!_isInitialized || IsDead)
        {
            return;
        }
        if(!GameManager.Instance.IsPlaying)
        {
            return;
        }
        _attackTimer = Mathf.Max(0, _attackTimer - Time.deltaTime);

        UpdateTarget();

        switch (_currentState)
        {
            case TroopState.Moving:
                HandleMovement();
                break;
            case TroopState.Attacking:
                HandleAttack();
                break;
            case TroopState.AttackingBase:
                HandelBaseAttack();
                break;
        }
    }

    private void UpdateTarget()
    {
        _currentTarget = _laneManager.GetClosestEnemy(this);
        if (_currentTarget != null && IsTargetInRange())
        {
            _currentState = TroopState.Attacking;
        }
        else if(IsBaseInRange())
        {
            _currentState = TroopState.AttackingBase;
        }
        else
        {
            _currentState = TroopState.Moving;
        }
    }
    private void HandleMovement()
    {

        Vector3 direction = _team == Team.Player ? Vector3.right : Vector3.left;
        Team opposingTeam = _team == Team.Player ? Team.Enemy : Team.Player;

        Transform destination = _laneManager.GetSpawnPoint(_lane, opposingTeam);
        if (destination == null)
        {
            return;
        }

        float remainingDistance = Vector3.Dot(destination.position - transform.position, direction);

        float movement = Mathf.Min(_troopDefinition.MovementSpeed * Time.deltaTime, Mathf.Max(0f, remainingDistance - _troopDefinition.AttackRange));

        if (_currentTarget != null)
        {
            float targetDistance = Vector3.Dot(_currentTarget.transform.position - transform.position, direction);

            if (targetDistance >= 0f)
            {
                movement = Mathf.Min(movement, Mathf.Max(0f, targetDistance - _troopDefinition.AttackRange));
            }

        }
        transform.position += direction * movement;
    }
    private void HandleAttack()
    {
        if (_currentTarget == null || _currentTarget.IsDead || !IsTargetInRange())
        {
            _currentState = TroopState.Moving;
            return;
        }

        if (_attackTimer > 0f)
        {
            return;
        }

        _currentTarget.TakeDamage(_troopDefinition.AttackDamage);

        _attackTimer = _troopDefinition.AttackCooldown;
    }
    private void HandelBaseAttack()
    {
        if (!IsBaseInRange())
        {
            _currentState = TroopState.Moving;
            return;
        }
        if (_attackTimer > 0f)
        {
            return;
        }
        _targetBase.TakeDamage(_troopDefinition.AttackDamage);
        _attackTimer = _troopDefinition.AttackCooldown;
    }
    private bool IsTargetInRange()
    {
        if (_currentTarget == null)
        {
            return false;

        }
        float distance = Mathf.Abs(transform.position.x - _currentTarget.transform.position.x);

        return distance <= _troopDefinition.AttackRange + 0.001f;
    }

    private bool IsBaseInRange()
    {
        if(_targetBase == null || _targetBase.IsDestroyed)
        {
            return false;
        }
        Team opposingTeam = _team == Team.Player? Team.Enemy: Team.Player;
        Transform destination = _laneManager.GetSpawnPoint(_lane, opposingTeam);
        if(destination==null)
        {
            return false;
        }
        float distance = Mathf.Abs(destination.position.x - transform.position.x);
        return distance <= _troopDefinition.AttackRange + 0.001f;
    }
    public void TakeDamage(float damage)
    {
        if (!_isInitialized || IsDead || damage <= 0f)
        {
            return;
        }

        float lost = Mathf.Min(_currentHealth, damage);
        _currentHealth -= lost;
        if (_feedback != null)
            _feedback.ShowHit(lost, _currentHealth / _troopDefinition.MaxHealth);

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        _currentState = TroopState.Dead;
        _laneManager.UnregisterTroop(this);
        _isInitialized = false;
        Destroy(gameObject, _feedback == null ? 0f : TroopFeedback.NumberLifetime);

    }
    private void SetupVisuals()
    {
        if (_spriteRenderer == null)
            return;

        _spriteRenderer.color = _team == Team.Player ? _playerColor : _enemyColor;

        _spriteRenderer.flipX = _team == Team.Enemy;
    }
    private void OnDestroy()
    {
        if (_isInitialized && _laneManager != null)
        {
            _laneManager.UnregisterTroop(this);
        }
    }
}
