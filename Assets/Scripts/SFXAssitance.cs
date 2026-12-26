using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SFXAssitance : MonoBehaviour
{
    [SerializeField]private ItemData itemData;
    [SerializeField]private int reloadpoint;
    [SerializeField] private GameObject shellEjectLocation;

    [SerializeField]private GameObject magobject;
    [SerializeField]private float fallingcount;
    [SerializeField] private AudioClip[] shellDrop;
    private Rigidbody2D rb;

    public void PlayReloadSound()
    {
        AudioSource.PlayClipAtPoint(itemData.reloadSound[reloadpoint], transform.position, 5f);
    }

 
    public void DropMag()
    {
        GameObject createmag = Instantiate(magobject, transform.position, transform.rotation);

        rb = createmag.AddComponent<Rigidbody2D>();
        rb.velocity = Vector2.one;
        rb.gravityScale = 5f;
        createmag.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
        createmag.GetComponent<SpriteRenderer>().sortingOrder = 1;

        StartCoroutine(StopMag(fallingcount, rb));
        Destroy(createmag, 3f);
    }


    IEnumerator StopMag(float fallingdelay, Rigidbody2D rigidbody2D)
    {
        yield return new WaitForSeconds(fallingdelay);

        rigidbody2D.velocity = Vector2.zero;
        rigidbody2D.gravityScale = 0f;
        rigidbody2D.angularVelocity = 0f;
    }
    IEnumerator BounceMag(GameObject shell, float fallingdelay, Rigidbody2D rb, Transform visual)
    {
        yield return new WaitForSeconds(fallingdelay); // shell hits the ground here
        
        // Stop the fall, like your original code
        rb.gravityScale = 0f;
        rb.velocity = new Vector2(rb.velocity.x, 0f) * Random.Range(0.3f, 0.7f); // linearVelocity in Unity 6+
        rb.angularVelocity *= Random.Range(0.3f, 0.7f);

        int hops = Random.Range(2, 5);               // 2 to 4 hops
        float hopSpeed = Random.Range(1.8f, 3.2f);   // first hop strength
        float hopDecay = Random.Range(0.4f, 0.6f);   // how much each hop shrinks
        float gravity = 12f;
        float heightScale = 0.1f;
        AudioSource.PlayClipAtPoint(shellDrop[Random.Range(0, shellDrop.Length)], transform.position, 5f);

        for (int i = 0; i < hops; i++)
        {
            float height = 0f;
            float vel = hopSpeed;

            while (true)
            {
                vel -= gravity * Time.deltaTime;
                height += vel * Time.deltaTime;
                if (height <= 0f) break;

                visual.position = rb.transform.position + Vector3.up * height * heightScale;
                yield return null;
            }

            visual.position = rb.transform.position;

            // Random scatter on each landing
            rb.velocity *= Random.Range(0.4f, 0.8f);
            rb.velocity += Random.insideUnitCircle * 0.3f;
            rb.angularVelocity = Random.Range(-300f, 300f) * (1f - (float)i / hops);

            hopSpeed *= hopDecay;
        }

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        shell.GetComponent<SpriteRenderer>().sortingLayerName = "Default";
    }
    
    public void ShellEject()
    {
        var shellGameObject = itemData.shellEject;
        var shell = Instantiate(shellGameObject, shellEjectLocation.transform.position, Quaternion.identity);
        float ejectionForce  = Random.Range(12f, 17f);
        float ejectionTorque = Random.Range(14f, 17f) * (Random.value < 0.5f ? -1f : 1f);
        float shellLifetime  = 6f;
        
        
        Rigidbody2D shellRb = shell.AddComponent<Rigidbody2D>();
        shellRb.velocity = Vector2.zero;

        Vector2 ejectDirection = -shellEjectLocation.transform.TransformVector(Vector3.right).normalized;
        shellRb.AddForce(ejectDirection * ejectionForce, ForceMode2D.Impulse);
        shellRb.AddTorque(ejectionTorque * Random.value, ForceMode2D.Impulse);

        float fallingDelay = 1f;
        StartCoroutine(BounceMag(shell, fallingDelay,shellRb, shell.transform));
        
        Destroy(shell.gameObject, shellLifetime);
    }


}
