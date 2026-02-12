using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public enum SunState
{
    Idle,
    Collecting
}
public class Sun : MonoBehaviour
{
    public int value=50;
    public float lifeTime=10f;
    public float moveDuration=3f;
    private SunState _state=SunState.Idle;


    void Update()
    {
        if (_state != SunState.Idle)
        {
            lifeTime -= Time.deltaTime;
            if (lifeTime <= 0)
            {
                Destroy(gameObject);
            }
        } 
    }
    public void JumpTo(Vector3 targetPos, float duration)
    {
        Vector3 centerPos = (transform.position + targetPos) / 2;
        float distance = Vector3.Distance(transform.position, targetPos);
        Vector3 topPos=centerPos;
        topPos.y += distance/2;
        transform.DOPath(new Vector3[] { transform.position, topPos, targetPos },
            duration, PathType.CatmullRom).SetEase(Ease.OutQuad);//先快后慢
    }

    public void Collect()
    {
        if (_state != SunState.Idle) return;
        print("开始收集");
        _state = SunState.Collecting;

        // 4. 让阳光移动到目标位置
        transform.DOMove(SunManager.Instance.GetTextWorldPositionUnderCamera(), moveDuration)
            .SetEase(Ease.OutQuad).OnComplete(() =>
            {
                print("获得" + value + "阳光");
                print("此时阳光在"+transform.position);
            SunManager.Instance.AddSunPoint( value);
            Destroy(gameObject);
        });
    }
    
}
