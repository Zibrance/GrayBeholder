using System.Collections.Generic;
using GameHelper.Structs;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public Delay delay;
    public Clamped clamped;
    public List<Item> items;
    public Item currentItem { get; private set; }
    public int selectedSlot;

    public delegate void OnSlotChanged(int slot, int slotBefore);
    public event OnSlotChanged onSlotChanged;

    InventoryUI inventoryUI;

    void Start()
    {
        inventoryUI = FindFirstObjectByType<InventoryUI>();

        if (inventoryUI != null)
            inventoryUI.Initialize(this);
        else
            Debug.LogError("InventoryUI not found!");
    }

    void Update()
    {
        if (Mouse.current == null || items == null || items.Count == 0)
            return;

        int lastSlot = selectedSlot;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0)
        {
            Debug.Log($"Scroll value: {scroll}");

            selectedSlot += scroll > 0 ? 1 : -1;
        }

        selectedSlot = Mathf.Clamp(
            selectedSlot, 0, items.Count - 1);

        currentItem = items[selectedSlot];

        if (selectedSlot != lastSlot)
        {
            Debug.Log($"Slot changed: {lastSlot} -> {selectedSlot}");

            onSlotChanged?.Invoke(selectedSlot, lastSlot);
        }
    }
}