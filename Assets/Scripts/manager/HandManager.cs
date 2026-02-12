using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[Serializable]
public class ItemSprite{
    public ItemType itemType;
    public Sprite sprite;//静态图
}

public class HandManager : MonoBehaviour
{
    public static HandManager Instance { get; private set; }
    
    // 映射表
    public List<ItemSprite> itemSprites;
    // 手持物品的统一模板
    public GameObject handGameObjectPrefab;
    
    // 玩家的手部对象
    private GameObject _handGameObject;
    private Card _card;
    
    
    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // 取消
        if (Input.GetMouseButtonDown(1) && _handGameObject != null)
        {
            Destroy(_handGameObject);
            _handGameObject = null;
            _card = null;
        }
        
    }

    private Sprite GetItemSprite(ItemType itemType)
    {
        foreach (ItemSprite itemSprite in itemSprites)
        {
            if (itemSprite.itemType == itemType)
            {
                return itemSprite.sprite;
            }
        }
        Debug.LogError("没有找到对应的sprite");
        return null;
    }
    
    
    public bool SetHandItem(Card card)
    {
        if (_handGameObject != null) return false;
        _handGameObject = Instantiate(handGameObjectPrefab, transform);
        HandItem handItem = _handGameObject.GetComponent<HandItem>();
        handItem.itemType = card.itemType;
        _handGameObject.GetComponent<SpriteRenderer>().sprite = GetItemSprite(card.itemType);
        _card = card;
        return true;
    }
    
    /// <summary>
    /// 处理单元格点击（玩家1专用）
    /// </summary>
    public void OnCellClick(Cell cell)
    {
        if (_handGameObject == null) return;
        print("use card");
        _card.Use(cell);
        print("destroy hand");
        Destroy(_handGameObject);
        _handGameObject = null;
        _card = null;
    }
    
    
}
