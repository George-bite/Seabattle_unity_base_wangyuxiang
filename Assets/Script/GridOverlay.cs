using UnityEngine;

public class GridOverlay : MonoBehaviour
{
    public int width = 16;
    public int height = 20;
    public Color gridColor = Color.white;
    // 增加一个选项，是否要以中心对齐
    public bool centerGrid = true;

    private void OnDrawGizmos()
    {
        Gizmos.color = gridColor;

        float startX = 0;
        float startY = 0;

        // 如果选择居中，计算起始坐标的偏移量
        if (centerGrid)
        {
            startX = -width / 2f;
            startY = -height / 2f;
        }

        // 画竖线
        // 这里的 i 代表第几条线，从 0 到 width 共 width+1 条线
        for (int i = 0; i <= width; i++)
        {
            // 当前线的 x 坐标 = 起始 x + 线的序号
            float xPos = startX + i;
            // 线段从底端 (startY) 画到顶端 (startY + height)
            Gizmos.DrawLine(new Vector3(xPos, startY, 0), new Vector3(xPos, startY + height, 0));
        }

        // 画横线
        // 这里的 i 代表第几条线，从 0 到 height 共 height+1 条线
        for (int i = 0; i <= height; i++)
        {
            // 当前线的 y 坐标 = 起始 y + 线的序号
            float yPos = startY + i;
            // 线段从左端 (startX) 画到右端 (startX + width)
            Gizmos.DrawLine(new Vector3(startX, yPos, 0), new Vector3(startX + width, yPos, 0));
        }
    }
}