using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    /// <summary>
    /// 鼠标位置
    /// </summary>
    private Vector3 mousePos;

    private Vector3Int cellPosition;

    [SerializeField] private Grid grid;

    void Update()
    {

        // 获取鼠标的世界坐标
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // 获取精确的格子坐标（基于距离检测）
        cellPosition = grid.WorldToCell(mousePos);

        Debug.Log($"mousePos = {mousePos}   cellPosition = {cellPosition}");
    }
}
