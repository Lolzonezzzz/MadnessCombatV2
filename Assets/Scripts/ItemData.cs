using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;


[CreateAssetMenu (menuName = "Create a weapon", fileName = "ItemData")]
public class ItemData : ScriptableObject
{
    public string itemname;
    public WeaponTypes weaponTypes;
    [Header("Gunz Settings")]
    public float damage = 5;
    public float range = 40;
    public float fireRate = 1;
    public float bulletSpeed = 20;
    public int bulletPirecing = 1;
    public float meleeArc;
    public StatusEffects statusEffectOnHit;
    public Crosshairs crosshairs;
    public int statusEffectCooldown;
    public int burstCount = 1;
    
    [Header("Shotgun Settings")]
    public int bulletsPerShot = 1;
    public int bulletSpread = 5;

    [Header("Explosives Settings")] 
    public int explosionRadius;
    
    [Header("Reload Settings")]
    public int ammoCapacity = 0;

    public int MaxCapacity = 6;
    public int gunReloadSpeed = 1;
    
    [Header("Icons,GunModel and Sounds")]
    public Sprite icon;
    public GameObject gunModel;
    public GameObject shellEject;
    public AudioClip equipSound;
    public AudioClip firingSound;
    public AudioClip[] reloadSound;
    public bool hasMultipleFiringAnim;
    public Vector3 holdOffset;
    
    public enum StatusEffects
    {
        None,
        Bleed_I,
        Bleed_II,
        Bleed_III,
        Poision,
        Poision_II,
        Poision_III,
        Shock,
        Concussion,
        Rupture,
        Fatique,
        Freezing,
        Fear_I,
        Fear_II,
        Fear_III,
    }

    public enum Crosshairs
    {
        Cross,
        Circle
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
        
    }
    
    
    public enum WeaponTypes { Pistols,  Rifles, Shotguns, MachineGuns, Explosives, Knives, Axes, Machetes, Saws, Hands, }

}
