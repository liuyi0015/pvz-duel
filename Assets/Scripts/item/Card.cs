using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public ItemType itemType;
    public Camp camp;//在CardList赋值
    
    public virtual void OnClick()
    {
        if (camp != Camp.Player1) return;//对手的牌不能点击
        Outline outline= GetComponentInChildren<Outline>();
        if(outline) outline.enabled = true;
        HandManager.Instance.SetHandItem(this);
    }
    
    public virtual bool Use(Cell cell)
    {
        Outline outline= GetComponentInChildren<Outline>();
        if(outline) outline.enabled = false;
        return true;
    }
}
