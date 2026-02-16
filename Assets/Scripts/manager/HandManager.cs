
using UnityEngine;


public class HandManager : MonoBehaviour
{
    public static HandManager Instance { get; private set; }
    
    // 手持物品的统一模板
    public GameObject handGameObjectPrefab;
    //玩家1
    public CardList cardList1;
    private GameObject _handGameObject1;
    private Card _card1;
    //玩家2
    public CardList cardList2;
    private GameObject _handGameObject2;
    private Card _card2;
    
    
    private void Awake()
    {
        Instance = this;
    }
    

    void Update()
    {
        // 右键取消
        if (Input.GetMouseButtonDown(1))
        {
            CancelSelect(Camp.Player1);
        }
        
    }

    
    public bool SetHand1Item(Card card)
    {
        if (_handGameObject1 != null) return false;
        _handGameObject1 = Instantiate(handGameObjectPrefab, transform);
        HandItem handItem = _handGameObject1.GetComponent<HandItem>();
        handItem.itemType = card.itemType;
        handItem.camp = Camp.Player1;
        _card1 = card;
        return true;
    }

    public bool SetHand2Item(Card card)
    {
        if (_handGameObject2 != null) return false;
        _handGameObject2 = Instantiate(handGameObjectPrefab, transform);
        HandItem handItem = _handGameObject2.GetComponent<HandItem>();
        handItem.itemType = card.itemType;
        handItem.camp = Camp.Player2;
        _card2 = card;
        return true;
    }

    public void Select2Card(int index)
    {
        cardList2.cards[index].OnSelect();
    }

    public void CancelSelect(Camp camp)
    {
        if (camp==Camp.Player1&&_handGameObject1 != null)
        {
            Destroy(_handGameObject1);
            _handGameObject1 = null;
            _card1.OnCancel();
            _card1 = null;
        }

        else if (camp == Camp.Player2 && _handGameObject2 != null)
        {
            Destroy(_handGameObject2);
            _handGameObject2 = null;
            _card2.OnCancel();
            _card2 = null;
        }
    }
    /// 处理单元格点击（玩家1专用）
    public void Use1Card(Cell cell)
    {
        if (_handGameObject1 == null) return;
        if (!_card1.Use(cell)) return;
        Destroy(_handGameObject1);
        _handGameObject1 = null;
        _card1 = null;
    }
    ///  玩家2专用
    public void Use2Card(Cell cell)
    {
        if (_handGameObject2 == null) return;
        if (!_card2.Use(cell)) return;
        Destroy(_handGameObject2);
        _handGameObject2 = null;
        _card2 = null;
    }
    
    
    
}
