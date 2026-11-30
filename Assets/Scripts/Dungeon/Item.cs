using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public Color color=Color.white;
    public  KeyType keyType=KeyType.None;
}
