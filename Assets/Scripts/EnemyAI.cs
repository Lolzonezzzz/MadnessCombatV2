using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;



public class EnemyAI : MonoBehaviour
{
    [SerializeField]private float speed;
    public AIType aiType;

    [SerializeField] float separationRadius = 1.5f;
    [SerializeField] float separationForce = 4f;
    [SerializeField] LayerMask enemyMask;
    private Transform _target;
    private NavMeshAgent _agent;
    public float angle;
    [HideInInspector]public Vector2 direction; 
    [SerializeField]private ItemData[] itemData;
    private GunManagement _gun;
    [SerializeField] public Attacks[] attackPatterns;

    [ShowIf("aiType", AIType.Rusher)] [SerializeField]
    private bool startAttacking;
    
    [ShowIf("aiType", AIType.Rusher)] [SerializeField]
    private float attackCooldown;
    
    [ShowIf("aiType", AIType.Shooter)][SerializeField]
    private float headshotpreference;// how likely to shoot a headshot
    
    [ShowIf("aiType", AIType.Shooter)]
    public ShootingType shootingType;
    
    [ShowIf("aiType", AIType.Shooter)]
    private float _magazine;

    [ShowIf("aiType", AIType.Shooter)]
    [SerializeField]private float fireTimer;
    
    [ShowIf("aiType", AIType.Shooter)]
    [SerializeField]private float distanceToDetectPlayer = 15;
    
    [ShowIf("aiType", AIType.Shooter)]
    [SerializeField]private float aimingDelay = 2;

    [ShowIf("aiType", AIType.Shooter)] [SerializeField]
    private GameObject[] playerBodyPart;

    private Animator _animator;
    public bool facingRight, facingUp, facingDown;

    private SpriteRenderer _headRenderer;
    private SpriteRenderer _torsoRenderer;
 
    [Space(40)]
    [Header("Body Parts")]
    public GameObject Head;
    [SerializeField] private GameObject Torso;
    [SerializeField] private GameObject[] Legs;
    
    private SpriteRenderer[] _legRenderers;
    
    [HideInInspector] public bool IsKnockedBack;
    [SerializeField] private float knockbackDuration = 0.2f;
    private Coroutine _knockbackCoroutine;
    
    public float switchMargin = 0.15f;
    public bool enemyHorizontal = true;

    public enum AIType
    {
        Rusher, // Chases the player.
        Shooter, // Shoots the player at a certain distance.
    }

    public enum ShootingType
    {
       SEMI_SLOW,
       SEMI_FAST,
       BURST_SLOW,
       BURST_FAST
    }

    
    private bool _startFiring;
            
    Vector2 origin = default;
    Vector2 dir = default;
    float dist = 0;
    private bool _isDoingAnAttack;
    
    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player").transform;
        _agent =  GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
        _agent.updateUpAxis = false;
        _gun = gameObject.GetComponentInChildren<GunManagement>();
        fireTimer = 0.1f;
        
        
        _animator = GetComponent<Animator>();
        _headRenderer = Head.GetComponent<SpriteRenderer>();
        _torsoRenderer = Torso.GetComponent<SpriteRenderer>();
        _legRenderers = new SpriteRenderer[Legs.Length];
        for (int i = 0; i < Legs.Length; i++)
            _legRenderers[i] = Legs[i].GetComponent<SpriteRenderer>();

        playerBodyPart = new GameObject[_target.childCount];
        for (int i = 0; i < _target.childCount; i++)
        {
            playerBodyPart[i] = _target.GetChild(i).gameObject;
        }
        
        /*
        _gun.WeaponSwitching(itemData[Random.Range(0, itemData.Length)]);
        if (_gun.aimPoint != null)
        {
            aiType = AIType.Shooter;
            _magazine = _gun.maxCapacity;
        }
        else
        {
            aiType = AIType.Rusher;
        }
        */
        _pickrandombodypart = playerBodyPart[Random.Range(0, 2)].transform;
        
        _slot = Random.insideUnitCircle.normalized * Random.Range(3f, 5f);
        _agent.radius = 1f;
        _agent.obstacleAvoidanceType = UnityEngine.AI.ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        _agent.avoidancePriority = Random.Range(30, 70);
    }
    
    
    void ApplySeparation()
    {
        // ReSharper disable once Unity.PreferNonAllocApi
        var hits = Physics2D.OverlapCircleAll(transform.position, separationRadius, enemyMask);
        Vector2 push = Vector2.zero;
        int n = 0;
        foreach (var h in hits)
        {
            if (h.gameObject == gameObject) continue;
            Vector2 diff = (Vector2)transform.position - (Vector2)h.transform.position;
            if (diff.sqrMagnitude > 0.001f) { push += diff.normalized / Mathf.Max(diff.magnitude, 0.1f); n++; }
        }
        if (n > 0) _agent.Move(push / n * separationForce * Time.deltaTime);
    }


    private bool _isShooting;
    private bool _aimLocked;
    private Transform _pickrandombodypart;
    private Vector2 _slot;


    void Update() // handles enemy type and aiming
    {

        if (IsKnockedBack) return;
        if (_aimLocked) return; // frozen while charging a shot so the telegraph line holds still
        switch (aiType)
        {
            case AIType.Rusher:
                //RushPlayer();
                break;
            case AIType.Shooter:
                if (!_isShooting)
                {
                    //StartCoroutine(ShootThePlayer());
                    //CheckdistancetoPlayer();
                }

                break;
        }

        TryAttack();


        if (aiType == AIType.Shooter)
        {
            direction = (_pickrandombodypart.position - transform.position).normalized;
        }
        else
        {
            direction = (_agent.destination - transform.position).normalized;
        }
        
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (aiType == AIType.Shooter && _pickrandombodypart.name == "Head")
        {
            angle -= headshotpreference;
        }
       // RotateEnemy();
        
        ApplySeparation();
    }


    private float _nextAttackTime;
    public int attackIndex;
    
    

    
    private void TryAttack()
    {
        if (attackPatterns == null || attackPatterns.Length == 0) return;
        if (Time.time < _nextAttackTime) return;

        Attacks attack = attackPatterns[attackIndex];
        attackIndex = (attackIndex + 1) % attackPatterns.Length; 

        if (!attack) return;

        _nextAttackTime = Time.time + attack.cooldown;
        StartCoroutine(PerformAttack(attack));
    }


    
    private IEnumerator PerformAttack(Attacks attack)
    {
        _isDoingAnAttack = true; // keep the field and its check in Update
        _agent.isStopped = true;

        attack.Execute(transform);
        yield return new WaitForSeconds(attack.cooldown);

        _agent.isStopped = false;
        _isDoingAnAttack = false;
    }
    
    private Quaternion _headRotation;
    /*
    void RotateEnemy() // handles enemy directions
    {
        bool horizontal = Mathf.Abs(direction.x) > Mathf.Abs(direction.y);
        Vector3 scale = transform.localScale;
        
        _animator.SetBool("Moving", _agent.velocity.sqrMagnitude > 0);
        //_animator.SetBool("IsRunning", _agent.velocity.sqrMagnitude > 0);
        if (horizontal)
        {
            facingRight = direction.x > 0;
            scale.x = facingRight ? 1f : -1f;  
            transform.localScale = scale;
            SetFlip(!facingRight);
            _headRenderer.sortingOrder = 2;
            
            _animator.SetFloat("LookX", 1);
            _animator.SetFloat("XInput", -1);
            _animator.SetFloat("Yinput", 0);
            _animator.SetFloat("LookY", 0);
            

        }
        else
        {
            facingUp = direction.y > 0;
            facingDown = direction.y < 0;
            scale.x = 1;
            transform.localScale = scale;
            SetFlip(false);
            _headRenderer.sortingOrder = facingUp ? 0 : 2;
            
            _animator.SetFloat("LookX", 0);
            _animator.SetFloat("LookY", 1);
            _animator.SetFloat("XInput",0);
            _animator.SetFloat("Yinput", -1);
        }
        float headscale = 0.8476f;
        Vector2 vector2 = Head.transform.localScale;
        vector2.x = (horizontal && facingRight ? headscale : -headscale);
        vector2.y = (horizontal && !facingRight ? -headscale : headscale);
        Head.transform.localScale = vector2;
        _headRotation = horizontal
            ? Quaternion.Euler(0, 0, facingRight ? angle : -angle)
            : Quaternion.identity;
    }
    
    void LateUpdate()
    {
        Head.transform.localRotation = _headRotation;
        var hits = Physics2D.OverlapCircleAll(transform.position, 2f, enemyMask);
        Vector2 push = Vector2.zero; int n = 0;
        foreach (var h in hits)
        {
            if (h.gameObject == gameObject) continue;
            Vector2 d = (Vector2)transform.position - (Vector2)h.transform.position;
            if (d.sqrMagnitude > 0.001f) { push += d.normalized / Mathf.Max(d.magnitude, 0.1f); n++; }
        }
        if (n > 0) transform.position += (Vector3)(push / n * 8f * Time.deltaTime);
    }

    [ShowIf("aiType", AIType.Rusher)] [SerializeField]
    private float meleeRange = 2f;

    [ShowIf("aiType", AIType.Rusher)] [SerializeField]
    private float meleeCooldown = 1f;

    private float _meleeTimer;

    void RushPlayer()
    {
        _agent.SetDestination(_target.position + (Vector3)_slot);
        _agent.speed = speed;

        if (_agent.remainingDistance <= meleeRange && _meleeTimer <= 0)
        {
            _agent.SetDestination(transform.position);
            //StartCoroutine(_gun.EnemySwingMeleeScript(_target.position));
            _meleeTimer = meleeCooldown;
        }
        else
        {
            _meleeTimer -= Time.deltaTime;
        }
    }

 

    IEnumerator ShootThePlayer()
    {
        _isShooting = true;
        _aimLocked = false;

        
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0 && Vector2.Distance(transform.position, _target.position) <= _gun.heldGunId.range)
        {
            int burstcounter = 1; // 1 is the default

            float burstcoundown = 0.5f; // default

            switch (shootingType)
            {
                case ShootingType.SEMI_SLOW:
                    burstcounter = 1;
                    burstcoundown = 0.7f;
                    break;
                case ShootingType.SEMI_FAST:
                    burstcounter = 1;
                    burstcoundown = 0.5f;
                    break;
                case ShootingType.BURST_SLOW:
                    burstcounter = Random.Range(3, 7);
                    burstcoundown = 0.3f;
                    break;
                case ShootingType.BURST_FAST:
                    burstcounter = Random.Range(3, 7);
                    burstcoundown = 0.1f;
                    break;
                    
            }

            _agent.SetDestination(transform.position);
            _pickrandombodypart = playerBodyPart[Random.Range(0, 2)].transform;
            if (_magazine > 0)
            {
                
                callForPlayerDirection();
              //  if (Physics2D.Raycast(origin, dir, dist, _gun.wallMask)) 
                {
                    _agent.SetDestination(_target.position); 
                    _agent.speed = speed;
                    _isShooting = false;
                    yield break;
                }
                
                for (int i = burstcounter; i > 0; i--)
                {
                    
                    float offset = Random.Range(-_gun.heldGunId.bulletSpread + 2, _gun.heldGunId.bulletSpread);
                    Debug.Log("Aiming at: " + _pickrandombodypart.name);
                    Vector2 targettedPos = default;
                    
                    ItemData gun = _gun.heldGunId;

                    float trackTime     = Mathf.Clamp(gun.fireRate * 1f, 0.3f, 1.5f);   // how long the enemy tracks the player
                    const float sampleInterval = 0.1f;

                    int samples = Mathf.Max(1, Mathf.RoundToInt(trackTime / sampleInterval));

                    for (int v = 0; v < samples; v++)
                    {
                        callForPlayerDirection();
                        //targettedPos = _gun.EnemyDirectionToShoot(_pickrandombodypart.position, 1, dist);
                        yield return new WaitForSeconds(sampleInterval);
                    }

                    _aimLocked = true;
                    
                   // _gun.EnemyShoot(targettedPos, offset);
                    
                    _startFiring  = true;

                    if (_startFiring)
                    {
                        _gun.heldGunId.GetComponent<Animator>().Play("Firing");
                        AudioSource.PlayClipAtPoint(_gun.heldGunId.firingSound, transform.position, 6f);
                    }


                    _magazine--;
                
                    yield return new WaitForSeconds(burstcoundown);
                    _startFiring = false;
                    _aimLocked = false;
                }
            }
            else
            {
                _aimLocked = false;
                StartCoroutine(Reloading());
            }

            fireTimer = 0.2f;

        }

        _aimLocked = false;
        yield return new WaitForSeconds(0.1f);
        _isShooting = false;
    }

   IEnumerator Reloading()
    {
        _gun.heldGunId.GetComponent<Animator>().Play("Reloading");
        while (_gun.animator != null && _gun.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        _magazine = _gun.heldGunId.ammoCapacity;}
    }

    void CheckdistancetoPlayer()
    {
        if (Vector2.Distance(transform.position, _target.position) <= distanceToDetectPlayer)
        {
            _agent.speed = 0;
        }
        else
        {
            _agent.SetDestination(_target.position + (Vector3)_slot);
            _agent.speed = speed;
        }
    }
    
    
    void callForPlayerDirection()
    {
         origin = _gun.aimPoint.position;
        dir = ((Vector2)_pickrandombodypart.position - origin).normalized;
        dist = Vector2.Distance(origin, _pickrandombodypart.position);
    }
    
    
    private void SetFlip(bool flip)
    {
        _headRenderer.flipX = flip;
        _torsoRenderer.flipX = flip;
        foreach (var leg in _legRenderers)
            leg.flipX = flip;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, 12 + distanceToDetectPlayer);
    }
    */
}
