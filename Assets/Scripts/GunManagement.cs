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
    public GameObject weaponPositionPoint;
    public GameObject aimPoint;
    public ItemData heldGunId;
    private GameObject _heldGun;
    private Animator _gunAnimator;
    
    // Weapon Handeling
    private float angle;
    private bool _canUseWeapon;
    


    private void Update()
    {
        HandleInputs();

    }

    void LateUpdate()
    {
        FollowMouse();
    }


    private void HandleInputs()
    {
        if (Input.GetMouseButton(0) && _canUseWeapon)
        {
            
        }
    }

    private void FollowMouse()
    {
        Vector3 mousePosition = UtilsClass.GetMouseWorldPosition();
        Vector3 aimDirection = (mousePosition - transform.position).normalized;
        float angle =  Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        
        if(!_heldGun) return;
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
        
        weaponPositionPoint.transform.localScale = localScale;
    }

    public void SwitchWeapon(ItemData weapon)
    {
        if (heldGunId == weapon) return;
        
        Destroy(_heldGun);
        if (!weaponPositionPoint) return;
        _heldGun = Instantiate(weapon.gunModel, Vector3.zero, weaponPositionPoint.transform.rotation);
        heldGunId = weapon;
        for (int i = 0; i < _heldGun.transform.childCount; i++) // locates _aimPoint
        {
            aimPoint = _heldGun.transform.GetChild(i).gameObject;
            if (aimPoint.name == "AimPoint") break;
        }
        
        _heldGun.transform.parent = weaponPositionPoint.transform;
        _gunAnimator = _heldGun.GetComponent<Animator>();
        _gunAnimator.Play("Equip");
    }
}
