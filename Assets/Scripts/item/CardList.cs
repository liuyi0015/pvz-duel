using UnityEngine;

public enum InputType
{
    Mouse,
    Keyboard
}
public class CardList: MonoBehaviour
{
    public Camp camp;
    public InputType inputType;
    [Header("0应该是铲子")]
    public Card[] cards;
    private void Start()
    { 
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Init(camp,inputType);
        }
    }
}