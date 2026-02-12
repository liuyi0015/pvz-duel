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

    public Vector3 GetTextPosition()
    {
        Vector3 worldPos= Camera.main.WorldToScreenPoint(sunPointText.transform.position);
        print(worldPos);
        worldPos.z = 0;
        return worldPos;
    }
}
