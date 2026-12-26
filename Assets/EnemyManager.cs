using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }
    
    [SerializeField] private int maxAttackers = 2;
    readonly HashSet<Object> _enemies = new HashSet<Object>();

    void Awake() => Instance = this;

    public bool TryTakeToken(Object enemy)
    {
        if (_enemies.Contains(enemy)) return true;
        if (_enemies.Count >= maxAttackers) return false;
        _enemies.Add(enemy);
        return true;
    }

    public void ReturnToken(Object enemy) => _enemies.Remove(enemy);
    
}
