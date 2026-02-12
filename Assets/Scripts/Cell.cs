using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    private Plant _plant;

    public void OnMouseDown()
    {
        print("Cell Trigger");
        HandManager.Instance.OnCellClick( this);
    }

    /// <summary>
    /// 设置植物（通用方法）
    /// </summary>
    public void SetPlant(Plant plantPrefab, Camp camp)
    {
        if (_plant != null) return;
        //实例化
        Vector3 pos = transform.position;
        pos.y -= 0.3f;
        _plant = Instantiate(plantPrefab, pos, Quaternion.identity); 
        _plant.GetComponent<CampComponent>().camp = camp;
    }
    
    /// <summary>
    /// 移除植物（通用方法）
    /// </summary>
    public void RemovePlant(Camp camp)
    {
        if (_plant == null) return;
        if (_plant.GetComponent<CampComponent>().camp != camp) return;
        Destroy(_plant.gameObject);
        _plant = null;
    }

    /// <summary>
    /// 召唤僵尸（通用方法）
    /// </summary>
    public void SummonZombie(Zombie zombiePrefab, Camp camp)
    {
        Vector3 pos = transform.position;
        pos.y -= 0.3f;
        Zombie zombie = Instantiate(zombiePrefab, pos, Quaternion.identity);
        zombie.GetComponent<CampComponent>().camp = camp;
    }
}
