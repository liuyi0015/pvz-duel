
using System;
using UnityEngine;

public class KeyEventManager:MonoBehaviour
{
    public KeyCode moveUp=KeyCode.W;
    public KeyCode moveDown=KeyCode.S;
    public KeyCode moveLeft=KeyCode.A;
    public KeyCode moveRight=KeyCode.D;
    public KeyCode generateEntity=KeyCode.Space;
    public KeyCode[] selectCards ={ KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,KeyCode.Alpha6,KeyCode.Alpha7,KeyCode.Alpha8,KeyCode.Alpha9};
    public KeyCode shovel = KeyCode.Alpha0;
    public KeyCode cancel = KeyCode.Backspace;
    private void Update()
    {
        if (Input.GetKeyDown(moveUp))
        {
            CellsManager.Instance.CellUp();
        }
        if (Input.GetKeyDown(moveDown))
        {
            CellsManager.Instance.CellDown();
        }
        if (Input.GetKeyDown(moveLeft))
        {
            CellsManager.Instance.CellLeft();
        }
        if (Input.GetKeyDown(moveRight))
        {
            CellsManager.Instance.CellRight();
        }
        if (Input.GetKeyDown(generateEntity))
        {
            CellsManager.Instance.GetCurrentCell().Trig(Camp.Player2);
        }
        for(int i=0;i<selectCards.Length;i++)
        {
            if(Input.GetKeyDown(selectCards[i]))HandManager.Instance.Select2Card(i+1);
        }
        if (Input.GetKeyDown(shovel))
        {
            HandManager.Instance.Select2Card(0);
        }
        if (Input.GetKeyDown(cancel))
        {
            HandManager.Instance.CancelSelect(Camp.Player2);
        }
    }
}