using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Camera cam;

    public Transform playerToFollow;

    public float HeightOffset;

    public bool RotateMiniMap;

    // Update is called once per frame

    
    void Update()
    {
        cam.transform.position = new Vector3(playerToFollow.position.x, HeightOffset, playerToFollow.position.z);
        if (RotateMiniMap)
        {
            cam.transform.rotation = Quaternion.Euler(90, playerToFollow.rotation.y, playerToFollow.rotation.z);
        }
    }
}
