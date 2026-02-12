using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SunManager : MonoBehaviour
{
    public static SunManager Instance { get; private set; }
    public int sunPoint=0;
    public TextMeshProUGUI sunPointText;
    public GameObject sunTargetPoint;
    

    private void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        updateText();
    }


    private void updateText()
    {
        sunPointText.text=sunPoint.ToString();
    }
    public void AddSunPoint(int point)
    {
        sunPoint+=point;
        updateText();
    }
    public void SubSunPoint(int point)
    {
        sunPoint-=point;
        updateText();
    }

    public Vector3 GetTextWorldPositionUnderCamera()
    {
        Vector3 worldPos= Camera.main.ScreenToWorldPoint(sunTargetPoint.transform.position);
        worldPos.z = 0;
        return worldPos;
    }
}
