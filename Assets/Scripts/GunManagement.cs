using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CodeMonkey.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class GunManagement : MonoBehaviour
{
    private EnemyAI _enemyAI;
    // manages Weapon Switching
    public Transform weaponPositionPoint;
    public Transform aimPoint;
    public ItemData heldGunId;
    private GameObject _heldGun;
    private Animator _gunAnimator;
    
    // Weapon Handeling
    public float angle;
    private bool _canUseWeapon = true;
    private ClothesScript _clothesScript;
    
    // Weapon Firing
    [SerializeField]
    private GameObject bulletPrefab;
    public LayerMask targetMask;
    public float finalSpreadAngle;
    Inventory _inventory;

    private void Start()
    {
        _inventory = transform.parent.GetComponentInChildren<Inventory>();
        _clothesScript = transform.parent.GetComponentInChildren<ClothesScript>();
        _enemyAI = gameObject.GetComponentInParent<EnemyAI>();
    }

    private void Update()
    {
        ChangeGunLayer();
        if (!gameObject.transform.parent.CompareTag("Player")) return;
        StartCoroutine(HamdleInputs());
    }

    void LateUpdate()
    {
        if (transform.parent.CompareTag("Player")) FollowMouse();
        WeaponToAngle();
        
        if (!_heldGun) return;
        _heldGun.transform.localRotation = Quaternion.Euler(0, 0, 0);
        _heldGun.transform.localPosition = Vector3.zero;
    }

    void ChangeGunLayer()
    {
        if (!_heldGun)return;
        Transform gunPartsParent = _heldGun.GetComponentsInChildren<Transform>(true)
            .FirstOrDefault(t => t.name == "GunParts");
        Transform[] gunParts = gunPartsParent.GetComponentsInChildren<Transform>();
        
        Transform leftHand = _heldGun.transform.GetChild(1).Find("Left Hand");
        Transform rightHand = _heldGun.transform.GetChild(1).Find("Right Hand");

        if (!leftHand)
        {
            leftHand = _heldGun.transform.Find("Left Hand");
            rightHand = _heldGun.transform.Find("Right Hand");
        }
        
        foreach (Transform child in gunPartsParent)
        {
            child.GetComponent<SpriteRenderer>().sortingLayerName = _clothesScript.facing == ClothesScript.FacingDirection.Back ? "GunFacingUp" : "Gun";
        }
        leftHand.GetComponent<SpriteRenderer>().sortingLayerName = _clothesScript.facing == ClothesScript.FacingDirection.Back ? "GunFacingUp" : "Gun";
        rightHand.GetComponent<SpriteRenderer>().sortingLayerName = _clothesScript.facing == ClothesScript.FacingDirection.Back ? "GunFacingUp" : "Gun";
    }
    IEnumerator CheckGunAnimationStatus(string animName)
    {
        yield return null; // wait one frame so the animator actually enters the state

        while (_gunAnimator.GetCurrentAnimatorStateInfo(0).IsName(animName) &&
               _gunAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
    }
    
    IEnumerator HamdleInputs()
    {
        if (EventSystem.current.IsPointerOverGameObject()) yield break;
        if (Input.GetMouseButton(0) && _canUseWeapon && aimPoint && _inventory.ammo[_inventory.itemCount] != 0)
        {
            _canUseWeapon = false;
            for (int burst = 0; burst < heldGunId.burstCount; burst++)
            {
                _gunAnimator.Play("Firing",0,0f);
                AudioSource.PlayClipAtPoint(heldGunId.firingSound, transform.position, 5f);
                _inventory.ammo[_inventory.itemCount]--;
                for (int i = 0; i < heldGunId.bulletsPerShot; i++)
                {
                    CalculateSpread();
                    FireBullet();
                }
                
                if (heldGunId.bulletSpread > 1 || transform.parent.CompareTag("Enemy")) yield return new WaitForSeconds(0.1f);
            }
            yield return new WaitForSeconds(heldGunId.fireRate);
            _canUseWeapon = true;
        }
        
        

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (_inventory.ammoreserve == 0 || _inventory.ammo[_inventory.itemCount] == heldGunId.MaxCapacity) yield break;
            StartCoroutine(Reloading());
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            if (_inventory.items.Count == 0) yield break;
            ThrowWeapon();
        }
    }

    public IEnumerator EnemyFiring(int bursts)
    {
        if (!_canUseWeapon) yield break;
        _canUseWeapon = false;
        for (int burst = 0; burst < bursts; burst++)
        {
            _gunAnimator.Play("Firing",0,0f);
            AudioSource.PlayClipAtPoint(heldGunId.firingSound, transform.position, 5f);
            _enemyAI.capacity--;
            for (int i = 0; i < heldGunId.bulletsPerShot; i++)
            {
                CalculateSpread();
                FireBullet();

            }
                
            if (bursts > 1) yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(heldGunId.fireRate);
        _canUseWeapon = true;
    }

    private float _spreadAngle;
    private Quaternion _bulletSpread;
    private Vector3 _shootingDirection;
    public Vector2 playerAim;
    void CalculateSpread()
    {
        _spreadAngle = Random.Range(-heldGunId.bulletSpread / 2f, heldGunId.bulletSpread / 2f);
        Vector2 aim = transform.TransformVector(Vector2.right).normalized;
        _shootingDirection = Quaternion.Euler(0, 0, _spreadAngle) * aim;
        _bulletSpread = Quaternion.Euler(0, 0, angle); // for the trail script
        finalSpreadAngle = _spreadAngle;


    }

    void FireBullet()
    {
        var hit = Physics2D.Raycast(aimPoint.position, _shootingDirection, heldGunId.range, targetMask);
        var trail = Instantiate(bulletPrefab, aimPoint.transform.position, _bulletSpread);
            
        var trailScript = trail.GetComponent<BulletTrail>();
        if (hit.collider != null)
        {
            HealthScript healthScript = hit.collider.GetComponentInParent<HealthScript>();
            print(healthScript);
            if (healthScript != null)
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("EnemyHead"))
                {
                    trailScript.SetTargetPosition(hit.point);
                    healthScript.OnDamageTaken(HealthScript.BodyParts.Head ,heldGunId.damage ,healthScript.transform.parent.gameObject);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("EnemyTorso"))
                {
                    trailScript.SetTargetPosition(hit.point);
                    healthScript.OnDamageTaken(HealthScript.BodyParts.Torso,heldGunId.damage,healthScript.transform.parent.gameObject);
                }
                
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("PlayerHead"))
                {
                    trailScript.SetTargetPosition(hit.point);
                    healthScript.OnDamageTaken(HealthScript.BodyParts.Head ,heldGunId.damage ,healthScript.transform.parent.gameObject);
                }
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("PlayerTorso"))
                {
                    trailScript.SetTargetPosition(hit.point);
                    healthScript.OnDamageTaken(HealthScript.BodyParts.Torso,heldGunId.damage,healthScript.transform.parent.gameObject);
                }
            }
        }
        else
        {
            Vector3 endPosition = aimPoint.position + _shootingDirection * heldGunId.range;
            trailScript.SetTargetPosition(endPosition);
        }
    }

    private void FollowMouse()
    {
        Vector3 mousePosition = UtilsClass.GetMouseWorldPosition();
        mousePosition.z = 0f;
        Vector3 aimDirection = (mousePosition - transform.position).normalized;
        angle =  Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        playerAim = aimDirection;
        
        //Debug.DrawLine(transform.position, mousePosition, Color.red);
    }

    void WeaponToAngle()
    {
        transform.eulerAngles = new Vector3(0, 0, angle);
        Vector3 localScale = Vector3.one;
        if (transform.parent.CompareTag("Enemy")) localScale.x = 1;
        if (angle > 90 || angle < -90)
        {
            localScale.y = -1f;
        }
        else
        {
            localScale.y = 1f;
        }
        
        transform.localScale = localScale;
    }

   public IEnumerator Reloading()
    {
        _canUseWeapon = false;
        if (_inventory != null)
        {
            if (_inventory.ammo[_inventory.itemCount] < heldGunId.MaxCapacity && _inventory.ammo[_inventory.itemCount] > 0)
            {
                _gunAnimator.Play("SemiReloading");
                yield return StartCoroutine(CheckGunAnimationStatus("SemiReloading"));
                
                _inventory.ammoreserve -= heldGunId.MaxCapacity - _inventory.ammo[_inventory.itemCount];
                _inventory.ammo[_inventory.itemCount] += heldGunId.MaxCapacity - _inventory.ammo[_inventory.itemCount];
            }
            else if (_inventory.ammoreserve <= heldGunId.MaxCapacity && _inventory.ammo[_inventory.itemCount] == 0)
            {
                _gunAnimator.Play("Reloading");
                yield return StartCoroutine(CheckGunAnimationStatus("Reloading"));

                _inventory.ammo[_inventory.itemCount] = _inventory.ammoreserve;
                _inventory.ammoreserve = 0;
            }
            else if (_inventory.ammo[_inventory.itemCount] == 0)
            {
                _gunAnimator.Play("Reloading");
                yield return StartCoroutine(CheckGunAnimationStatus("Reloading"));
                
                _inventory.ammo[_inventory.itemCount] = heldGunId.MaxCapacity;
                _inventory.ammoreserve -= heldGunId.MaxCapacity;
            }
            _canUseWeapon = true;
        }

        if (transform.parent.CompareTag("Player")) yield break;
        _gunAnimator.Play("Reloading");
        yield return StartCoroutine(CheckGunAnimationStatus("Reloading"));
        _enemyAI.capacity = heldGunId.MaxCapacity;
        _canUseWeapon = true;
    }

    void ThrowWeapon()
    {
        Destroy(_gunAnimator);
        var thrownGun = Instantiate(_heldGun, transform.position, transform.rotation);
        thrownGun.layer = LayerMask.NameToLayer("ItemPickUP");
        thrownGun.GetComponent<AudioSource>().enabled = false;
        Rigidbody2D rb = thrownGun.AddComponent<Rigidbody2D>();
        ItemPickUp itemPickUp = thrownGun.GetComponent<ItemPickUp>();

        itemPickUp.enabled = true;
        
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.angularVelocity = 720f;
        rb.drag = 4f;
        rb.angularDrag = 3f;
        rb.AddForce(transform.right * 100, ForceMode2D.Impulse);
        rb.AddTorque(-50 * Random.value, ForceMode2D.Impulse);
        
        _inventory.RemoveItem();
        Destroy(_heldGun);
        _heldGun = null;
        aimPoint = null;
        heldGunId = null;
    }



    public IEnumerator SwitchWeapon(ItemData weapon)
    {
        if (heldGunId == weapon) yield break;
        if (transform.parent.CompareTag("Enemy") && _heldGun) yield break;
        
        Destroy(_heldGun);
        _canUseWeapon = false;
        if (!weaponPositionPoint) yield break;
        _heldGun = Instantiate(weapon.gunModel, Vector3.zero, Quaternion.identity, weaponPositionPoint);
        _heldGun.layer = LayerMask.NameToLayer("Gun");
        _heldGun.tag = "Weapons";
        heldGunId = weapon;
        Transform foundAim = _heldGun.transform.Find("AimPoint");
        if (foundAim != null) aimPoint = foundAim;
        _gunAnimator = _heldGun.GetComponent<Animator>();
        if (_gunAnimator != null)
        {
            _gunAnimator.Play("Equip");
            AudioSource.PlayClipAtPoint(heldGunId.equipSound, transform.position, 5f);
            yield return StartCoroutine(CheckGunAnimationStatus("Equip"));
            _canUseWeapon = true;
        }
    }
}
