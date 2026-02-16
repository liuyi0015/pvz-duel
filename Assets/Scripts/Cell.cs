using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    private Plant _plant;

    public void OnSelect()
    {
        //颜色加深
        var color = GetComponent<SpriteRenderer>().color;
        color.a = 255;
        GetComponent<SpriteRenderer>().color = color;
    }
    
    public void OffSelect()
    {
        var color = GetComponent<SpriteRenderer>().color;
        color.a = 0;
        GetComponent<SpriteRenderer>().color = color;
    }

    public void OnMouseDown()
    {
        Trig(Camp.Player1);
    }

    public void Trig(Camp  camp)
    {
        print("Cell Trigger");
        if(camp==Camp.Player1) HandManager.Instance.Use1Card( this);
        if(camp==Camp.Player2) HandManager.Instance.Use2Card( this);
    }
    
    /// <summary>
    /// 设置植物（通用方法）
    /// </summary>
    public void SetPlant(Plant plantPrefab, Camp camp)
    {
        if (_plant != null ) return;
        //实例化
        Vector3 pos = transform.position;
        pos.y -= 0.3f;
        _plant = Instantiate(plantPrefab, pos, Quaternion.identity); 
        _plant.GetComponent<CampComponent>().camp=camp;
    }
    
    /// <summary>
    /// 移除植物（通用方法）
    /// </summary>
    public void RemovePlant(Camp camp)
    {
        if (!CampUtil.IsOwner(_plant.gameObject,camp)) return;
        Destroy(_plant.gameObject);
        _plant = null;
    }

    /// <summary>
    /// 召唤僵尸（通用方法）
    /// </summary>
    public void SummonZombie(Zombie zombiePrefab,Camp camp)
    {
        Vector3 pos = transform.position;
        if (camp == Camp.Player1) pos.x = -7f;
        else if (camp == Camp.Player2) pos.x = 7f;
        pos.y -= 0.3f;
        Zombie zombie = Instantiate(zombiePrefab, pos, Quaternion.identity);
        zombie.GetComponent<CampComponent>().camp = camp;
    }

    public bool Isplanted()
    {
        return _plant != null;
    }
}
