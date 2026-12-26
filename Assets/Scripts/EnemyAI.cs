using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions.Must;
using Random = UnityEngine.Random;

public class EnemyAI : MonoBehaviour
{
  private NavMeshAgent _navMeshAgent;
  private Animator _animator;
  public Transform player;
  private GunManagement _gunManagement;
  private EnemyDirections _enemyDirections;
  
  
  static readonly int MovingHash = Animator.StringToHash("Moving");
  static readonly int XInputHash = Animator.StringToHash("XInput");
  static readonly int YInputHash = Animator.StringToHash("Yinput");
  private PlayerMovement.MovementDirection _movementDirection;

  private Vector2 _target;
  private Vector2 _away;
  private Vector2 _aimDirection;
  private LineRenderer aimLine;
  public float capacity;
  
  [SerializeField] float startThreshold = 0.2f;
  [SerializeField] float stopThreshold  = 0.05f;
  private float _timer;
  private AttackingState _attackingState;
  
  // Customizeable enemyStats
  [SerializeField]private ItemData[] weapons;
  [SerializeField] private LayerMask hitmask;
  [SerializeField]private float speed = 5;
  [SerializeField] private EnemyTypes enemyTypes = EnemyTypes.GRUNT;
  [SerializeField] private float range = 13f;
  [SerializeField] float aimTime = 0.5f, lockTime = 0.15f, cooldownTime = 0.3f;


  void Awake() => _navMeshAgent = GetComponent<NavMeshAgent>();
  
  private void Start()
  {
    _enemyDirections = gameObject.GetComponentInChildren<EnemyDirections>();
    player = GameObject.FindGameObjectWithTag("Player").transform;
    aimLine = gameObject.GetComponent<LineRenderer>();
    _animator = gameObject.GetComponentInChildren<Animator>();
    _navMeshAgent = GetComponent<NavMeshAgent>();
    _gunManagement = gameObject.GetComponentInChildren<GunManagement>();
    _navMeshAgent.updateRotation = false;
    _navMeshAgent.updateUpAxis = false;

    ItemData startingweapon = weapons[Random.Range(0, weapons.Length)];
    StartCoroutine(_gunManagement.SwitchWeapon(startingweapon));
    _navMeshAgent.speed = speed;

    capacity = startingweapon.MaxCapacity;
  }

  private void Update()
  {
    if (weapons.Length == 0)
    {
      Debug.LogError("no weapons found");
      return;
    }
  
    UpdateIndicator();
    ManageTypes();
    PlayAnimation();
    ManageStates();

  }


  void ManageTypes()
  {
    range = _gunManagement.heldGunId.range;
    float stopAt = 0.5f;
    switch (enemyTypes)
    {
      case EnemyTypes.GRUNT:
        _target = player.position;
        stopAt = range * 0.8f;
        break;
      case EnemyTypes.TANK:
        _target = (Vector2)player.position + _away * range * 0.8f;
        break;
      case EnemyTypes.FLANKER:
        GunManagement playerGun = player.GetComponentInChildren<GunManagement>();
        Vector2 toEnemy = transform.position - player.position;
        float cross = playerGun.playerAim.x * toEnemy.y - playerGun.playerAim.y * toEnemy.x;
        float side = cross >= 0f ? 1f : -1f;
        Vector2 dir = Quaternion.Euler(0f, 0f, side * 120) * playerGun.playerAim.normalized;
        _target = (Vector2)player.position + dir * range * 0.8f;
        stopAt = 0.5f;
        break;
    }
    
    Debug.DrawLine(transform.position, _target, Color.yellow);
    _navMeshAgent.isStopped = _attackingState == AttackingState.LOCK || Vector2.Distance(transform.position, _target) <= stopAt;
    
    if (!_navMeshAgent.isStopped)
      _navMeshAgent.SetDestination(_target);
  }

  void ManageStates()
  {
    Vector3 toPlayer = (player.position - transform.position).normalized;
    _away = (transform.position - player.position).normalized;
    _timer -= Time.deltaTime;
    
    if (_attackingState != AttackingState.LOCK)
      _aimDirection = toPlayer;
    switch (_attackingState)
    {
      case AttackingState.IDLE:
        if (Vector2.Distance(transform.position, player.position) <= range && EnemyManager.Instance.TryTakeToken(this)) Enter(AttackingState.AIM, aimTime);
        break;
      case AttackingState.AIM:
        if (_timer <= 0f) Enter(AttackingState.LOCK, lockTime);
        break;
      case AttackingState.LOCK:
        if (_timer <= 0f)
        {
          StartShooting();
          EnemyManager.Instance.ReturnToken(this);
          Enter(AttackingState.COOLDOWN, cooldownTime);
        }
        break;
      case AttackingState.COOLDOWN:
        if (_timer <= 0f) Enter(AttackingState.IDLE, 0f);
        break;
    }
    
    _gunManagement.angle =  Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg;
  }
  
  void OnDisable()
  {
    if (EnemyManager.Instance != null)
      EnemyManager.Instance.ReturnToken(this);
  }

  void PlayAnimation()
  {
    Vector2 velocity = _navMeshAgent.velocity;
    
    _animator.SetBool(MovingHash, !_navMeshAgent.isStopped);
    float angle = Mathf.Repeat(_gunManagement.angle + 45f, 360f);

    _movementDirection = angle switch
    {
      < 90f  => PlayerMovement.MovementDirection.Right,
      < 180f => PlayerMovement.MovementDirection.Up,
      < 270f => PlayerMovement.MovementDirection.Left,
      _      => PlayerMovement.MovementDirection.Down
    };
    
    
    if (_movementDirection == PlayerMovement.MovementDirection.Down || _movementDirection == PlayerMovement.MovementDirection.Up)
    {
      _animator.SetFloat("XInput", 0f);
      _animator.SetFloat("Yinput", _enemyDirections.facingUp ? -velocity.y : velocity.y);
    }
    else
    {
      _animator.SetFloat("XInput", _enemyDirections.facingRight ? -velocity.x : velocity.x);
    }
  }

  void UpdateIndicator()
  {
    bool aiming = _attackingState == AttackingState.AIM;
    bool locked = _attackingState == AttackingState.LOCK;
    aimLine.enabled = aiming || locked;
    if (!aimLine.enabled) return;

    Vector2 start = _gunManagement.aimPoint.position;
    Vector2 dir   = ((Vector2)_aimDirection).normalized;
    float range   = _gunManagement.heldGunId.range;

    RaycastHit2D hit = Physics2D.Raycast(start, dir, range, hitmask);
    Vector2 end = hit.collider != null ? hit.point : start + dir * range;

    aimLine.positionCount = 2;
    aimLine.SetPosition(0, start);
    aimLine.SetPosition(1, end);

    Color colour = new Color(1f, 0f, 0f, 0.35f);
    if (locked)
      colour = Mathf.Repeat(Time.time * 12f, 1f) < 0.5f ? Color.red : Color.white;

    aimLine.startColor = aimLine.endColor = colour;
    aimLine.widthMultiplier = locked ? 0.1f : 0.04f;
  }
  

  void StartShooting()
  {
    if (capacity == 0)
    {
      aimLine.enabled = false;
      StartCoroutine(_gunManagement.Reloading());
      aimLine.enabled = true;
    }
    else
    {
      StartCoroutine(_gunManagement.EnemyFiring(1));
    }
  }
  
  
  void Enter(AttackingState next, float duration)
  {
    _attackingState = next;
    _timer = duration;
  }


  private enum EnemyTypes
  {
    GRUNT,
    TANK,
    FLANKER
  }

  private enum AttackingState
  {
    IDLE,
    AIM,
    LOCK,
    COOLDOWN
  }
}
