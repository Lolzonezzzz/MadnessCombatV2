using System.Collections;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

public abstract class Attacks : ScriptableObject
{
    public float cooldown = 4;
    [Tooltip("If the attacks can it enemies as well")]
    public bool friendlyFire = false;
    
    public LayerMask targetted;
    
    public abstract void Execute(Transform self);

    public abstract void createDebris(Transform self);
}

