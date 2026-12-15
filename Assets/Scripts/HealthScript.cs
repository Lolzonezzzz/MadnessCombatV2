using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HealthScript : MonoBehaviour
{
    
    [HideInInspector] 
    public float brainhealth, headhealth, bodyhealth, hearthealth, lungshealth;
    public float Brainhealth, Headhealth, Bodyhealth, Hearthealth, Lungshealth;
    private float _invincibility;
    private bool _canTakeDamage = true;
    [SerializeField]public bool dashingInvincibility = true; 

    GameObject[] _playerBodyPart;

    public enum BodyParts
    {
        Head,
        Brain,
        Torso,
        Heart,
        Lungs,
        None
    }

    [SerializeField] private Vector2 knockbackForce;

    [SerializeField] private float detachDistance = 8f;
    private bool _isDead;
    private Transform _torso;
    [HideInInspector] public GameObject lastAttacker;

    private EnemyAI _enemyAI;

    private void Start()
    {
        _enemyAI = GetComponent<EnemyAI>();

        if (Brainhealth == 0 || Headhealth == 0 || Bodyhealth == 0 || Hearthealth == 0 || Lungshealth == 0)
        {
            Debug.LogError("A body part doesn't have a health number, it cannot have 0");
        }
        else
        {
            brainhealth = Brainhealth;
            headhealth = Headhealth;
            bodyhealth = Bodyhealth;
            hearthealth = Hearthealth;
            lungshealth = Lungshealth;
        }

        lastAttacker = GameObject.FindGameObjectWithTag("Player");

        _playerBodyPart = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            _playerBodyPart[i] = transform.GetChild(i).gameObject;
        }
    }

    public void DisableDeath()
    {
        _isDead = false;
        _torso = null;
    }



    private void Update()
    {
        if (_invincibility > 0)
            _invincibility -= Time.deltaTime;

        if (_invincibility <= 0)
            _canTakeDamage = true;

        if (!_isDead && (brainhealth <= 0 || headhealth <= 0 || bodyhealth <= 0 || hearthealth <= 0 || lungshealth <= 0))
        {
            //OnDeath();
        }

        if (_isDead && _torso != null && gameObject.CompareTag("Enemy"))
        {
            foreach (var rb in GetComponentsInChildren<Rigidbody2D>(true))
            {
                if (rb.gameObject == _torso.gameObject) continue;
                float dist = Vector2.Distance(_torso.position, rb.transform.position);
                if (dist > detachDistance)
                {
                    rb.transform.SetParent(null);
                    Destroy(rb.GetComponent<HingeJoint2D>());
                    Destroy(rb, 5f);
                }
            }
        }
    }

    public void OnDamageTaken(BodyParts bodypart, float damage, GameObject aggressor)
    {
        if (_canTakeDamage && dashingInvincibility)
        {
            switch (bodypart)
            {
                case BodyParts.Brain:
                    GetComponent<Animator>().Play("HeadHurt");
                    brainhealth -= damage;
                    break;
                case BodyParts.Head:
                    GetComponent<Animator>().Play("HeadHurt");
                    headhealth -= damage;
                    brainhealth -= (damage / 2);
                    break;
                case BodyParts.Torso:
                    GetComponent<Animator>().Play("BodyHurt");
                    bodyhealth -= damage;
                    hearthealth -= (damage / 2.4f);
                    lungshealth -= (damage / 1.4f);
                    break;
                case BodyParts.Heart:
                    GetComponent<Animator>().Play("BodyHurt");
                    hearthealth -= damage;
                    hearthealth -= (damage / 2.4f);
                    break;
                case BodyParts.Lungs:
                    GetComponent<Animator>().Play("BodyHurt");
                    lungshealth -= damage;
                    break;
            }

            brainhealth = Mathf.Clamp(brainhealth, 0, Brainhealth);
            headhealth = Mathf.Clamp(headhealth, 0, Headhealth);
            bodyhealth = Mathf.Clamp(bodyhealth, 0, Bodyhealth);
            hearthealth = Mathf.Clamp(hearthealth, 0, Hearthealth);
            lungshealth = Mathf.Clamp(lungshealth, 0, Lungshealth);
            
            if (CompareTag("Player"))
            {
                _invincibility = 0;
                _canTakeDamage = false;
            }
            

            
            if (CompareTag("Player"))
            {
                Transform head = transform.Find("Head");
                if (head != null)
                {
                    Rigidbody2D headRb = head.GetComponent<Rigidbody2D>();
                    if (headRb != null)
                    {
                        Vector2 knockDir = ((Vector2)transform.position - (Vector2)aggressor.transform.position)
                            .normalized;
                        headRb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);
                    }
                }
            }


        }
    }

    public void RestoreHealth(BodyParts bodypart, float healingamount)
    {
        switch (bodypart)
        {
            case BodyParts.Brain:
                brainhealth += healingamount;
                break;
            case BodyParts.Head:
                headhealth += healingamount;
                break;
            case BodyParts.Torso:
                bodyhealth += healingamount;
                break;
            case BodyParts.Heart:
                hearthealth += healingamount;
                break;
            case BodyParts.Lungs:
                lungshealth += healingamount;
                break;
        }

        brainhealth = Mathf.Clamp(brainhealth, 0, Brainhealth);
        headhealth = Mathf.Clamp(headhealth, 0, Headhealth);
        bodyhealth = Mathf.Clamp(bodyhealth, 0, Bodyhealth);
        hearthealth = Mathf.Clamp(hearthealth, 0, Hearthealth);
        lungshealth = Mathf.Clamp(lungshealth, 0, Lungshealth);
  
    }

    public bool GetHealth(BodyParts bodypart)
    {
        bool isOffMax = false;
        switch (bodypart)
        {
            case BodyParts.Brain:
                isOffMax = brainhealth < Brainhealth;
                break;
            case  BodyParts.Head:
                isOffMax = headhealth < Headhealth;
                break;
            case BodyParts.Heart:
                isOffMax = hearthealth < Hearthealth;
                break;
            case   BodyParts.Lungs:
                isOffMax = lungshealth < Lungshealth;
                break;
            case BodyParts.Torso:
                isOffMax = bodyhealth < Bodyhealth;
                break;
                
        }

        return isOffMax;
    }


/*
    public void OnDeath()
    {
        if (_isDead) return;
        _isDead = true;

        foreach (var joint in GetComponentsInChildren<HingeJoint2D>(true))
        {
            joint.enabled = true;
        }

        foreach (var rb in GetComponentsInChildren<Rigidbody2D>(true))
        {
            rb.isKinematic = false;
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0;
            rb.drag = 10f;
            rb.angularDrag = 10f;
        }

        GetComponentInChildren<GunManagement>()?.OnDeath();

        foreach (var d in GetComponentsInChildren<Collider2D>(true))
        {
            d.isTrigger = false;
        }


        _torso = transform;

        GetComponent<Animator>().enabled = false;
        GetComponent<ClothesScript>().DeathPose();
        GetComponent<ClothesScript>().enabled = false;


        Rigidbody2D headrb;
        bool horizontal = false;
        if (gameObject.CompareTag("Enemy"))
        {
            GetComponent<EnemyAI>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
            GetComponent<LineRenderer>().enabled = false;
            horizontal = _enemyAI != null && Mathf.Abs(_enemyAI.direction.x) > Mathf.Abs(_enemyAI.direction.y);
            headrb = _enemyAI != null && _enemyAI.Head != null
                ? _enemyAI.Head.GetComponent<Rigidbody2D>()
                : GetComponentInChildren<Rigidbody2D>();
            Destroy(GetComponent<NavMeshAgent>());
            Destroy(GetComponent<Rigidbody2D>());
        }
        else
        {
            headrb = _playerBodyPart != null && _playerBodyPart.Length > 0 && _playerBodyPart[0] != null
                ? _playerBodyPart[0].GetComponent<Rigidbody2D>()
                : GetComponentInChildren<Rigidbody2D>();
            GetComponent<PlayerMovement>().enabled = false;
            PlayerDirection playerDirection = gameObject.GetComponent<PlayerDirection>();
            if (playerDirection != null)
            {
                playerDirection.enabled = false;
                horizontal = Mathf.Abs(playerDirection.direction.x) > Mathf.Abs(playerDirection.direction.y);
            }
        }




        GunManagement gunManagement = GetComponentInChildren<GunManagement>();
        if (gunManagement != null)
        {
            gunManagement.hands[0].SetActive(true);
            gunManagement.hands[1].SetActive(true);
        }

        if (gunManagement != null)
            gunManagement.RemoveWeaponOnDeath();


        if (headrb != null)
        {
            if (horizontal)
            {
                bool facingRight = true;
                if (_enemyAI != null) facingRight = _enemyAI.facingRight;
                else
                {
                    PlayerDirection pd = GetComponent<PlayerDirection>();
                    // PlayerDirection is disabled above; cached direction still readable.
                    // Fall back to localScale sign when direction is stale.
                    if (pd != null) facingRight = pd.direction.x >= 0f;
                }
                headrb.AddForce(new Vector2(facingRight ? -knockbackForce.x : knockbackForce.x, 0), ForceMode2D.Impulse);
            }
            else
            {
                bool facingUp = false;
                if (_enemyAI != null) facingUp = _enemyAI.facingUp;
                else
                {
                    PlayerDirection pd = GetComponent<PlayerDirection>();
                    if (pd != null) facingUp = pd.direction.y > 0f;
                }
                headrb.AddForce(new Vector2(0, facingUp ? -knockbackForce.x : knockbackForce.x), ForceMode2D.Impulse);
            }
        }
    }
    */
}
