using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();
    public List<int> ammo = new List<int>();
    public List<int> ammoreserve = new List<int>();

    private GunManagement _gunManagement;
    public int itemCount = 0;

    void Start()
    {
        _gunManagement = gameObject.transform.parent.GetComponentInChildren<GunManagement>();
    }

    public void EquipNew()
    {
        if (items.Count > 0)
        {
            itemCount = items.Count - 1;
            StartCoroutine(_gunManagement.SwitchWeapon(items[itemCount]));
        }
    }

    private void Update()
    {
        if (items.Count == 0) return;

        float scroll = Input.mouseScrollDelta.y;

        if (scroll > 0)
        {
            itemCount = (itemCount + 1) % items.Count;
            StartCoroutine(_gunManagement.SwitchWeapon(items[itemCount]));
        }
        else if (scroll < 0)
        {
            itemCount--;
            if (itemCount < 0) itemCount = items.Count - 1;
            StartCoroutine(_gunManagement.SwitchWeapon(items[itemCount]));
        }
    }

    public void AddItem(ItemData item)
    {
        items.Add(item);
        ammo.Add(items.Capacity);
        ammoreserve.Add(item.ammoCapacity + item.ammoCapacity / 2);
        EquipNew();
    }
}
