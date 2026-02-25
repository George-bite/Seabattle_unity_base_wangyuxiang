using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    public GridManager gridManager;
    public GameObject shipPrefab; // 在 Inspector 里把你的某个船模具拖到这里

    void Update()
    {
        // 检测鼠标左键点击
        if (Input.GetMouseButtonDown(0))
        {
            PlaceShip();
        }
    }

    void PlaceShip()
    {
        // 1. 获取鼠标点击的世界坐标
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // 2. 核心计算：将浮点数坐标转为整数网格索引（取整）
        int gridX = Mathf.FloorToInt(mousePos.x);
        int gridY = Mathf.FloorToInt(mousePos.y);

        // 获取当前船的尺寸
        Ship shipScript = shipPrefab.GetComponent<Ship>();
        int w = shipScript.width;
        int h = shipScript.height;

        // 3. 询问 GridManager 能不能放
        if (gridManager.CanPlaceShip(gridX, gridY, w, h))
        {
            // 4. 计算物体应该出现的中心点位置
            // 因为网格左下角是(0,0)，物体中心需要偏移 0.5f 才能对齐格子
            float spawnX = gridX + w / 2f;
            float spawnY = gridY + h / 2f;

            Instantiate(shipPrefab, new Vector3(spawnX, spawnY, 0), Quaternion.identity);

            // 5. 让大脑记住这个位置被占了
            gridManager.OccupyGrid(gridX, gridY, w, h);
        }
        else
        {
            Debug.Log("这里不能放船！");
        }
    }
}