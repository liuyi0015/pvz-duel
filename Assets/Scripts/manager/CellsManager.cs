using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 统一的网格管理系统，负责坐标映射和单元格管理
/// </summary>
public class CellsManager : MonoBehaviour
{
    public int column = 9;
    public int row = 5;
    private int _x = 9;
    private int _y = 3;
    public static CellsManager Instance { get; private set; }
    
    private void Awake()
    {
        Instance = this;
    }
    
    
    public Cell GetCurrentCell()
    {
        //直接获取对应名字的 cell
        return GameObject.Find($"Cell{_y}{_x}")?.GetComponent<Cell>();
    }
    /// 根据网格坐标获取单元格
    public Cell GetCell(int x, int y)
    {
        return GameObject.Find($"Cell{y}{x}")?.GetComponent<Cell>();
    }

    public void CellUp()
    {
        
        GetCurrentCell().OffSelect();
        if (_y > 1) _y--;
        GetCurrentCell().OnSelect();
    }
    public void CellDown()
    {
        GetCurrentCell().OffSelect();
        if (_y < row) _y++;
        GetCurrentCell().OnSelect();
    }
    public void CellLeft()
    {
        GetCurrentCell().OffSelect();
        if (_x > 1) _x--;
        GetCurrentCell().OnSelect();
    }
    public void CellRight()
    {
        GetCurrentCell().OffSelect();
        if (_x < column) _x++;
        GetCurrentCell().OnSelect();
    }
    
    
}