using UnityEngine;

public class Ship : MonoBehaviour
{
    [Header("舰船属性")]
    public string shipName; // 船的名字
    public int width;       // 占据的宽度（格子数）
    public int height;      // 占据的高度（格子数）

    // 以后可以在这里加：是否被击沉、血量等
}