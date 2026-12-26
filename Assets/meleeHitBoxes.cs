using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class meleeHitBoxes : MonoBehaviour
{
    private GunManagement _gunManagement;
    [SerializeField] private float meleeRadius, meleeArc = 120;

    void DoMeleeHit()
    {
        Vector2 origin = _gunManagement.aimPoint.position;
        Vector2 facing = ((Vector2)_gunManagement.playerAim).normalized;
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, meleeRadius, _gunManagement.targetMask);

        foreach (Collider2D hit in hits)
        {
            Vector2 toTarget = (Vector2)hit.transform.position - origin;
            if (Vector2.Angle(facing, toTarget) > meleeArc * 0.5f) continue;
            
            HealthScript healthScript = hit.GetComponentInParent<HealthScript>();
            if (hit.gameObject.layer == LayerMask.NameToLayer("EnemyHead"))
            {
                healthScript.OnDamageTaken(HealthScript.BodyParts.Head ,_gunManagement.heldGunId.damage ,healthScript.transform.parent.gameObject);
            }
            if (hit.gameObject.layer == LayerMask.NameToLayer("EnemyTorso"))
            {
                healthScript.OnDamageTaken(HealthScript.BodyParts.Torso,_gunManagement.heldGunId.damage,healthScript.transform.parent.gameObject);
            }
                
            if (hit.gameObject.layer == LayerMask.NameToLayer("PlayerHead"))
            {
                healthScript.OnDamageTaken(HealthScript.BodyParts.Head ,_gunManagement.heldGunId.damage ,healthScript.transform.parent.gameObject);
            }
            if (hit.gameObject.layer == LayerMask.NameToLayer("PlayerTorso"))
            {
                healthScript.OnDamageTaken(HealthScript.BodyParts.Torso,_gunManagement.heldGunId.damage,healthScript.transform.parent.gameObject);
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRadius);
    }
}
