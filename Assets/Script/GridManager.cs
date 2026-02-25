using UnityEngine;

public class GridManager : MonoBehaviour
{
    // 定义棋盘大小
    public int width = 16;
    public int height = 20;

    // 二维数组：0 表示空，1 表示有船
    private int[,] gridArray;

    void Awake()
    {
        gridArray = new int[width, height];
    }

    // 判断某个区域是否能放船
    public bool CanPlaceShip(int startX, int startY, int shipW, int shipH)
    {
        // 1. 越界检查
        if (startX < -width / 2 || startY < -height / 2 || startX + shipW > width /2 || startY + shipH > height / 2)
            return false;

        // 2. 重叠检查
        for (int x = startX; x < startX + shipW; x++)
        {
            for (int y = startY; y < startY + shipH; y++)
            {
                if (gridArray[x, y] != 0) return false; // 已经被占领
            }
        }
        return true;
    }

    // 真正把位置占领
    public void OccupyGrid(int startX, int startY, int shipW, int shipH)
    {
        for (int x = startX; x < startX + shipW; x++)
            for (int y = startY; y < startY + height; y++)
                gridArray[x, y] = 1;
    }
}