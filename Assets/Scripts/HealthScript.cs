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
    private Coroutine _hurtRoutine;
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
    private EnemyDirections _enemyDirections;
    private int _hurtlayer;

    private void Start()
    {
        _hurtlayer = GetComponent<Animator>().GetLayerIndex("Hurt");
        _enemyAI = GetComponentInParent<EnemyAI>();
        _enemyDirections = GetComponentInParent<EnemyDirections>();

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
                    PlayHurt("HeadHurt");
                    brainhealth -= damage;
                    break;
                case BodyParts.Head:
                    PlayHurt("HeadHurt");
                    headhealth -= damage;
                    brainhealth -= (damage / 2);
                    break;
                case BodyParts.Torso:
                    PlayHurt("BodyHurt");
                    bodyhealth -= damage;
                    hearthealth -= (damage / 2.4f);
                    lungshealth -= (damage / 1.4f);
                    break;
                case BodyParts.Heart:
                    PlayHurt("BodyHurt");
                    hearthealth -= damage;
                    hearthealth -= (damage / 2.4f);
                    break;
                case BodyParts.Lungs:
                    PlayHurt("BodyHurt");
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
    
    private void PlayHurt(string state)
    {
        if (_hurtRoutine != null) StopCoroutine(_hurtRoutine);
        _hurtRoutine = StartCoroutine(HurtRoutine(state));
    }

    private System.Collections.IEnumerator HurtRoutine(string state)
    {
        GetComponent<Animator>().SetLayerWeight(_hurtlayer, 1f);
        GetComponent<Animator>().Play(state, _hurtlayer, 0f);
        yield return null; // let the Animator enter the state

        while (!GetComponent<Animator>().GetCurrentAnimatorStateInfo(_hurtlayer).IsName("Idle"))
            yield return null;

        GetComponent<Animator>().SetLayerWeight(_hurtlayer, 0f);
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
}
