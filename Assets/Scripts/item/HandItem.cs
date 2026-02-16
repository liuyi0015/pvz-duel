using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemSprite{
    public ItemType itemType;
    public Sprite sprite;//静态图
}
public class HandItem : MonoBehaviour
{
    // 映射表
    public List<ItemSprite> itemSprites;
    public ItemType itemType;
    public Camp camp;

    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = GetItemSprite(itemType);
    }

    void Update()
    {
        if(camp==Camp.Player1) FollowCursor();
        if (camp == Camp.Player2) FollowCell();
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
    private void FollowCell()
    {
        Vector2 cellPosition = CellsManager.Instance.GetCurrentCell().transform.position;
        transform.position=cellPosition;
    }

    private void FollowCursor()
    {
        Vector3 targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        // 保持z轴不变
        targetPosition.z = transform.position.z;
        transform.position = targetPosition;
    }
    
}
