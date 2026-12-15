using System;
using System.Collections;
using System.Collections.Generic;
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
    private PlayerDirection _playerDirection;


    private void Start()
    {
        _playerDirection = gameObject.GetComponent<PlayerDirection>();
        
    }


    private void Update()
    {
        HandleInputs();
    }


    private void HandleInputs()
    {
        if (Input.GetMouseButton(0) && _canUseWeapon)
        {
            
        }
    }

    public void SwitchWeapon(ItemData weapon)
    {
        Inventory inventory = gameObject.GetComponentInParent<Inventory>();
        if (!weaponPositionPoint) return;
        _heldGun = Instantiate(weapon.gunModel,  weaponPositionPoint.transform.position, weaponPositionPoint.transform.rotation);
        heldGunId = weapon;
        for (int i = 0; i < _heldGun.transform.childCount; i++) // locates _aimPoint
        {
            aimPoint = _heldGun.transform.GetChild(i).gameObject;
            if (aimPoint.name == "AimPoint") break;
        }

        _heldGun.transform.parent = weaponPositionPoint.transform;
        _heldGun.transform.localPosition = weaponPositionPoint.transform.position;
        _gunAnimator = _heldGun.GetComponent<Animator>();
        _gunAnimator.Play("Equip");
    }
}
