using System.Collections.Generic;
using GameHelper.Structs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public Delay delay;
    public Clamped clamped;
    public List<Item> items;
    public Item currentItem{get; private set;}
    public int selectedSlot;
    public delegate void OnSlotChanged(int slot, int slotBefore);
    public event OnSlotChanged onSlotChanged;
    InventoryUI inventoryUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindFirstObjectByType<InventoryUI>().Initialize(this);
    }

    // Update is called once per frame
    void Update()
    {
        int lastSlot=selectedSlot;
           selectedSlot=Mathf.Clamp(selectedSlot+(int)Mouse.current.scroll.value.y,0,items.Count-1);
            currentItem=items[selectedSlot];
            if (selectedSlot!=lastSlot)
            {
                onSlotChanged.Invoke(selectedSlot,lastSlot);
            }
    }
}
