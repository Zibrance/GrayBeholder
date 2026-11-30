using UnityEngine;

public class Compass : MonoBehaviour
{
    public delegate void ChanceDirEventHandler(Direction dir);
    public event ChanceDirEventHandler OnChechedDir;

    float fromPositon = 300;
    float ToPositon = 0;

    int elapsedFrames;
 

    public void RaiseOnChechedDir(Direction dir)
    {
        OnChechedDir.Invoke(dir);
    }

    public void Start() => OnChechedDir += ChanceCompassDir;


    public void ChanceCompassDir(Direction dir)
    {
        // var eulerAngles = transform.eulerAngles;
        //transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, ConvertDirToInt(dir));
        fromPositon = transform.eulerAngles.z;
        ToPositon = ConvertDirToInt(dir);
        elapsedFrames = 0;
    }

    
    public static int ConvertDirToInt(Direction dir)
    {
        switch (dir)
        {
            case Direction.North: return 0;
            case Direction.East: return 90;
            case Direction.South: return 180;
            case Direction.West: return -90;
            default: return 0;
        }
    }

    float Lerp(float firstFloat, float secondFloat, float by)
    {
        return firstFloat * (1 - by) + secondFloat * by;
    }

    public void SetRotation(Quaternion quaternion)
    {
        transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, quaternion.eulerAngles.y*-1);
    }
}
