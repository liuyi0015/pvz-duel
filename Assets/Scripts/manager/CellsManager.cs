using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 统一的网格管理系统，负责坐标映射和单元格管理
/// </summary>
public class CellsManager : MonoBehaviour
{
    public static CellsManager Instance { get; private set; }
    
    private void Awake()
    {
        Instance = this;
    }
    
    
    /// <summary>
    /// 根据网格坐标获取单元格
    /// </summary>
    public Cell GetCell(Vector2Int gridPosition)
    {
        //直接获取对应名字的 cell
        return GameObject.Find($"Cell{gridPosition.y}{gridPosition.x}")?.GetComponent<Cell>();
    }
}