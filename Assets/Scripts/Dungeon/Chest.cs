using UnityEngine;

public class Chest : MonoBehaviour
{
    public Item item;
    public bool open;
    public void Open(Inventory inventory )
    {
        if (open)
        return;
        
       for (int i=0;i<inventory.items.Count;i++)
        {
            if (inventory.items[i]==null)
            {
                open=true;
                inventory.items[i]=item;
                break;
            }
        }
    }
}
