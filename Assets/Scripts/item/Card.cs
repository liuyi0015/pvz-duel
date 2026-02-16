
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public ItemType itemType;
    public Camp camp;
    private InputType _inputType;
    
    public void Init(Camp camp, InputType inputType)
    {
        this.camp = camp;
        _inputType = inputType;
    }
    public virtual void OnSelect()
    {
        Outline outline= GetComponentInChildren<Outline>();
        if(outline) outline.enabled = true;                                                                                                                             
        if(camp==Camp.Player1)HandManager.Instance.SetHand1Item(this);
        if(camp==Camp.Player2)HandManager.Instance.SetHand2Item(this);
    }
    public virtual void OnCancel()
    {
        Outline outline= GetComponentInChildren<Outline>();
        if(outline) outline.enabled = false;
    }

    public void OnClick()
    {
        //默认玩家1用鼠标，阻止玩家1选玩家2的卡
        if(camp==Camp.Player1) OnSelect();
    }
    
    public virtual bool Use(Cell cell)
    {
        Outline outline= GetComponentInChildren<Outline>();
        if(outline) outline.enabled = false;
        return true;
    }

}
