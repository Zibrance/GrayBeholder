
using GameHelper.Structs;

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class InventoryUI : MonoBehaviour
{
    int targetPos => slot < lastSlot ? 220 : -220;

    int lastSlot, slot;
    bool changed;
    Inventory inventory;
    RectTransform hotbar;
    CanvasGroup canvasGroup;
    SlotUI[] slots;

    Delay delay = Delay.Second;
    private Delay showTime = new(1.5f);

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        hotbar = transform.GetChild(0).GetComponent<RectTransform>();

        canvasGroup.alpha = 0;
    }

    public void Initialize(Inventory inventory)
    {
        this.inventory = inventory;

        slots = new SlotUI[hotbar.childCount];

        for (int i = 0; i < hotbar.childCount; i++)
        {
            slots[i] = hotbar.GetChild(i)
                .gameObject.AddComponent<SlotUI>();

            slots[i].index = i;
        }

        inventory.onSlotChanged += UpdateUI;
    }

    public void UpdateUI(int slot, int lastSlot)
    {
        if (changed == false)
        {
            this.lastSlot = lastSlot;

            for (int i = 0; i < slots.Length; i++)
                slots[i].SetItem(
                    inventory.items.ToArray(), lastSlot);

            changed = true;
        }

        this.slot = slot;
    }

    void Update()
    {
        if (inventory == null || canvasGroup == null)
            return;

        if (changed)
        {
            showTime.Tick(8);

            if (hotbar.anchoredPosition.x != targetPos)
            {
                hotbar.anchoredPosition = new(
                    Mathf.Lerp(0, targetPos, delay.time),
                    hotbar.anchoredPosition.y);

                delay.Tick(2);
            }
            else
            {
                hotbar.anchoredPosition = new(
                    0, hotbar.anchoredPosition.y);

                lastSlot += slot > lastSlot ? 1 : -1;

                for (int i = 0; i < slots.Length; i++)
                    slots[i].SetItem(
                        inventory.items.ToArray(), lastSlot);

                if (slot == lastSlot)
                    changed = false;

                delay.Reset();
            }
        }
        else
        {
            showTime.time = Mathf.Max(
                0, showTime.time - Time.deltaTime);
        }

        canvasGroup.alpha = Mathf.Clamp01(showTime.time);
    }

    void OnDestroy()
    {
        if (inventory != null)
            inventory.onSlotChanged -= UpdateUI;
    }

    public class SlotUI : MonoBehaviour
    {
        RectTransform rectTransform, parent;
        Image icon;
        bool hide;

        public int index;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            parent = transform.parent.GetComponent<RectTransform>();
            icon = GetComponent<Image>();
        }

        public void SetItem(Item[] items, int center)
        {
            if (items == null || items.Length == 0)
            {
                hide = true;
                icon.sprite = null;
                return;
            }

            int itemIndex = center + index + 4;

            hide = itemIndex > 17 || itemIndex < 9;

            itemIndex = (int)Mathf.Repeat(
                itemIndex, items.Length);

            icon.sprite = items[itemIndex] != null
                ? items[itemIndex].icon
                : null;

            icon.color = items[itemIndex] != null
                ? items[itemIndex].color.WithAlpha(icon.color.a)
                : Color.white.WithAlpha(icon.color.a);
        }

        public void Update()
        {
            rectTransform.sizeDelta = Vector2.one *
                ((880 - Mathf.Abs(
                    rectTransform.localPosition.x +
                    parent.localPosition.x)) / 880 * 100 + 100);

            icon.color = icon.color.WithAlpha(
                hide ? 0 : Mathf.Max(0,
                    (880 - Mathf.Abs(
                        rectTransform.localPosition.x +
                        parent.localPosition.x)) / 880));
        }
    }
}

public static class ColorExtensions
{
    public static Color WithAlpha(this Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }
}