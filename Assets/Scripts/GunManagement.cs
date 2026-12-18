using System;
using System.Collections;
using System.Collections.Generic;
using CodeMonkey.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class GunManagement : MonoBehaviour
{
    // manages Weapon Switching
    public Transform weaponPositionPoint;
    public Transform aimPoint;
    public ItemData heldGunId;
    private GameObject _heldGun;
    private Animator _gunAnimator;
    
    // Weapon Handeling
    private float angle;
    private bool _canUseWeapon = true;
    
    // Weapon Firing
    [SerializeField]
    private GameObject bulletPrefab;
    [SerializeField]
    private LayerMask targetMask;
    public float finalSpreadAngle;
    
    private void Update()
    {
        StartCoroutine(HamdleInputs());

    }

    void LateUpdate()
    {
        if (!_heldGun) return;
        _heldGun.transform.localRotation = Quaternion.Euler(0, 0, 0);
        _heldGun.transform.localPosition = Vector3.zero;
        FollowMouse();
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
        Inventory inventory =  GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>();
        if (Input.GetMouseButton(0) && _canUseWeapon && aimPoint && inventory.ammo[inventory.itemCount] != 0)
        {
            _canUseWeapon = false;
            for (int burst = 0; burst < heldGunId.burstCount; burst++)
            {
                _gunAnimator.Play("Firing");
                AudioSource.PlayClipAtPoint(heldGunId.firingSound, transform.position, 5f);
                inventory.ammo[inventory.itemCount]--; 
                for (int i = 0; i < heldGunId.bulletsPerShot; i++)
                {
                    CalculateSpread();
                    FireBullet();
                }
                
                if (heldGunId.bulletSpread > 1) yield return new WaitForSeconds(0.1f);
            }
            yield return new WaitForSeconds(heldGunId.fireRate);
            _canUseWeapon = true;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (inventory.ammoreserve == 0 || inventory.ammo[inventory.itemCount] == heldGunId.ammoCapacity) yield break;
            StartCoroutine(Reloading());
        }
    }

    private float _spreadAngle;
    private Quaternion _bulletSpread;
    private Vector3 _shootingDirection;
    void CalculateSpread()
    {
        _spreadAngle = Random.Range(-heldGunId.bulletSpread / 2f, heldGunId.bulletSpread/ 2f);
        _bulletSpread = transform.rotation * Quaternion.Euler(0, 0, _spreadAngle); // for the trail script
        _shootingDirection = _bulletSpread * Vector3.right; // this is for the raycast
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
            if (healthScript != null)
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("EnemyHead"))
                {
                    trailScript.SetTargetPosition(hit.point);
                    healthScript.OnDamageTaken((HealthScript.BodyParts)Random.Range(0, 1),heldGunId.damage,transform.parent.parent.gameObject);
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
        if(!_heldGun) return;
        Vector3 mousePosition = UtilsClass.GetMouseWorldPosition();
        mousePosition.z = 0f;
        Vector3 aimDirection = (mousePosition - transform.position).normalized;
        angle =  Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        
        //Debug.DrawLine(transform.position, mousePosition, Color.red);
        Debug.DrawRay(transform.position, transform.right * 3f, Color.green);
        
        transform.eulerAngles = new Vector3(0, 0, angle);
        Vector3 localScale = Vector3.one;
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

    IEnumerator Reloading()
    {
        _canUseWeapon = false;
        Inventory inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>();
        if (inventory != null)
        {
            if (inventory.ammo[inventory.itemCount] < heldGunId.ammoCapacity && inventory.ammo[inventory.itemCount] > 0)
            {
                _gunAnimator.Play("SemiReloading");
                yield return StartCoroutine(CheckGunAnimationStatus("SemiReloading"));
                
                inventory.ammoreserve -= heldGunId.ammoCapacity - inventory.ammo[inventory.itemCount];
                inventory.ammo[inventory.itemCount] += heldGunId.ammoCapacity - inventory.ammo[inventory.itemCount];
            }
            else if (inventory.ammoreserve <= heldGunId.ammoCapacity && inventory.ammo[inventory.itemCount] == 0)
            {
                _gunAnimator.Play("SemiReloading");
                yield return StartCoroutine(CheckGunAnimationStatus("SemiReloading"));

                inventory.ammo[inventory.itemCount] = inventory.ammoreserve;
                inventory.ammoreserve = 0;
            }
            else if (inventory.ammo[inventory.itemCount] == 0)
            {
                _gunAnimator.Play("Reloading");
                yield return StartCoroutine(CheckGunAnimationStatus("Reloading"));
                
                inventory.ammo[inventory.itemCount] = heldGunId.ammoCapacity;
                inventory.ammoreserve -= heldGunId.ammoCapacity;
            }
        }

        _canUseWeapon = true;

    }



    public IEnumerator SwitchWeapon(ItemData weapon)
    {
        if (heldGunId == weapon) yield break;
        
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
