using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

enum CardState
{
    Cooling,
    Ready,
    WaitingSun
}
public class PlantCard :Card
{
    private CardState _cardState = CardState.WaitingSun;
    private GameObject cardLight;
    private GameObject cardGrey;
    private Image cardMask;
    public Plant plantPrefab;
    public float cdTime;
    private float cdTimer = 0;
    public int needSunPoint;
    void Start()
    {
        print("PlantCard Start");
        // 自动查找子物体并赋值
        cardLight = transform.Find("CardLight")?.gameObject;
        cardGrey = transform.Find("CardGrey")?.gameObject;
    
        Transform cardMaskTrans = transform.Find("CardMask");
        if (cardMaskTrans != null)
            cardMask = cardMaskTrans.GetComponent<Image>();
    }

    void Update()
    {
        switch (_cardState)
        {
            case CardState.Cooling:
                coolingUpdate();
                break;
            case CardState.Ready:
                readyUpdate();
                break;
            case CardState.WaitingSun:
                waitingSunUpdate();
                break;
            default:
                break;
        }
    }
    


    private void coolingUpdate()
    {
        cdTimer+=Time.deltaTime;
        cardMask.fillAmount = (cdTime-cdTimer)/cdTime;
        
        if(cdTimer>=cdTime)
        {
            transitionToWaitingSun();
        }
    }
    private void readyUpdate()
    {
        if (SunManager.Instance.GetSun( camp) < needSunPoint)
        {
            transitionToWaitingSun();
        }
    }
    private void waitingSunUpdate()
    {
        if(SunManager.Instance.GetSun( camp)>=needSunPoint)
        {
            transitionToReady();
        }
    }

    private void transitionToWaitingSun()
    {
        _cardState=CardState.WaitingSun;
        cardLight.SetActive(false);
        cardGrey.SetActive(true);
        cardMask.gameObject.SetActive(false);
    }
    private void transitionToReady()
    {
        _cardState=CardState.Ready;
        
        cardLight.SetActive(true);
        cardGrey.SetActive(false);
        cardMask.gameObject.SetActive(false);
    }
    private void transitionToCooling()
    {
        _cardState=CardState.Cooling;
        cdTimer = 0;
        cardLight.SetActive(false);
        cardGrey.SetActive(true);
        cardMask.gameObject.SetActive(true);
    }

    public override void OnSelect()
    {
        if (SunManager.Instance.GetSun(camp) < needSunPoint) return;
        base.OnSelect();
    }

    public void Cost()
    {
        SunManager.Instance.SubSunPoint(needSunPoint, camp);
        transitionToCooling();
    }
    public override bool Use(Cell cell)
    {
        if (cell.Isplanted()) return false;
        cell.SetPlant(plantPrefab, camp);
        Cost();
        return base.Use(cell);
    }
}
