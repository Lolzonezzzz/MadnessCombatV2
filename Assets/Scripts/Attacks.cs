using UnityEngine;

[CreateAssetMenu(fileName = "GroundSlam", menuName = "Attacks/GroundSlam")]
public class GroundSlam : Attacks
{
    public float damage = 12;
    public int radius = 12;
    [SerializeField] private GameObject debrisGo;
    [SerializeField] private Sprite[] debris;
    private Animator _animator;
    
    [SerializeField] private float rollDistanceMin = 2f, rollDistanceMax = 4f;
    [SerializeField] private float rollForce = 8f;

    public override void Execute(Transform self)
    {
        _animator.Play("GroundSlam");
    }

    public override void createDebris(Transform self)
    {
        _animator = self.GetComponent<Animator>();
        Collider2D[] hits = Physics2D.OverlapCircleAll(self.position, radius, targetted);
        foreach(Collider2D hit in hits)
        {
            HealthScript healthScript = hit.GetComponentInParent<HealthScript>();
            healthScript.OnDamageTaken(HealthScript.BodyParts.Torso,damage, self.gameObject);
        }
        for (int i = 0; i < debris.Length; i++)
        {

            GameObject debis = Instantiate(debrisGo, self.transform.position, Quaternion.identity);
            debis.GetComponent<SpriteRenderer>().sprite = debris[i];
                    
            Rigidbody2D rb = debis.GetComponent<Rigidbody2D>();
            if (!rb) rb = debis.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.drag = 2.5f;
            rb.angularDrag = 2.5f;
            rb.constraints = RigidbodyConstraints2D.None;

            float ang = Random.Range(0f, 360f);
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            float dist = Random.Range(rollDistanceMin, rollDistanceMax);
            rb.AddForce(dir * rollForce * dist, ForceMode2D.Impulse);
            rb.angularVelocity = Random.Range(-720f, 720f);
            debis.isStatic = true;
            Destroy(debis, 2f); 
            
        }
    }




}