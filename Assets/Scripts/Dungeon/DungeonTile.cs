using Unity.VisualScripting;
using UnityEngine;


public enum TileType
{
    Wall,
    EdgeWall,
    RoomWall,
    Floor,
    RoomFloor,
    Door,
    LockedDoor,
    Chest
}
public enum KeyType
{
    None,
    Yellow,
    White,
    Red,
    Blue,
    Green
}

public class DungeonTile : MonoBehaviour
{
    [SerializeField] private GameObject wallVisual;
    [SerializeField] private GameObject lockedDoorVisual;
    [SerializeField] private GameObject floorVisual;
    [SerializeField] private GameObject pillarsVisual;
    [SerializeField] private GameObject chest;
    public GameObject currentChest;

    public TileType type = TileType.Wall;
    public KeyType key = KeyType.Yellow;
    private bool isWalkable = false;
    

    void Start()
    {
    }

    public void SetType(TileType type)
    {   
        this.type = type;
        if(type == TileType.Wall || type == TileType.EdgeWall || type == TileType.RoomWall){
            wallVisual.SetActive(true);
            floorVisual.SetActive(false);
            pillarsVisual.SetActive(false);
            lockedDoorVisual.SetActive(false);
            isWalkable = false;
        }
         if(type == TileType.LockedDoor){
            lockedDoorVisual.SetActive(true);
            wallVisual.SetActive(false);
            floorVisual.SetActive(false);
            pillarsVisual.SetActive(false);
            isWalkable = false;
        }
        if(type == TileType.Floor || type == TileType.RoomFloor || type == TileType.Door||type==TileType.Chest){
            wallVisual.SetActive(false);
            floorVisual.SetActive(true);
            lockedDoorVisual.SetActive(false);
            isWalkable = true;
            if (Random.value < 0.3f && type == TileType.Floor)
            {
                pillarsVisual.SetActive(true);
            }
            else
            {
                pillarsVisual.SetActive(false);
            }
        }
        if (type==TileType.Chest)
        {
          currentChest=  Instantiate(chest,transform.position,Quaternion.identity,transform);
        }
        else if (currentChest!=null)
        Destroy(currentChest);
    }
    public bool TryKey(Item key)
    {
        if (key.keyType==this.key)
        {
            SetType(TileType.Door);
            return this.key!=KeyType.None;
        }
        return false;
    }

    public bool IsWalkable()
    {
        return isWalkable;
    }
}