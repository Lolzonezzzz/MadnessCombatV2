using System;
using System.Collections;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public ItemData itemData;
    [SerializeField] private GameObject[] hands;
    
    private bool _canPickUp;
    private Vector3 _worldPos;

    public void PickUp(Inventory inventoryUI)
    {
        if (inventoryUI == null) return;
        inventoryUI.items.Add(itemData);
        inventoryUI.ammo.Add(itemData.MaxCapacity);
        inventoryUI.ammoreserve += (itemData.MaxCapacity * 3);
        inventoryUI.EquipNew();
        Destroy(gameObject);
    }

    private void OnEnable()
    {
        if (enabled)
        {
            for (int i = 0; i < hands.Length; i++)
            {
                if (hands[i] != null)
                {
                    hands[i].SetActive(false);
                }
            }
        }
        
        StartCoroutine(StopSlide(0.6f, this.GetComponent<Rigidbody2D>()));
    }

    void Update()
    {
        CheckForMouse();
        CheckPlayerDistance();
        HandleInputs();
    }

    void HandleInputs()
    {
        var distance = Vector2.Distance(_worldPos, this.transform.position);
        if (_canPickUp && Input.GetMouseButton(0) && distance < 2f)
        {
            PickUp(GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>());
        }
    }
    
    IEnumerator StopSlide(float delay, Rigidbody2D rb)
    {
        yield return new WaitForSeconds(delay);
        if (!rb) yield break;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    void CheckForMouse()
    {
        if (!Camera.main) return;
        _worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        _worldPos.z = 0;
    }

    private void CheckPlayerDistance()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        var distance = Vector2.Distance(player.transform.position, this.transform.position);

        if (distance < 4f) _canPickUp = true; else _canPickUp = false;
    }
}
