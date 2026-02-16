using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public enum SunState
{
    Idle,
    Moving,
    Collecting
}
public class Sun : MonoBehaviour
{
    public int value=50;
    public float lifeTime=5f;
    public float moveDuration=3f;
    private SunState _state=SunState.Idle;
    void Update()
    {
        if (_state == SunState.Idle)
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
        _state = SunState.Moving;
        Vector3 centerPos = (transform.position + targetPos) / 2;
        float distance = Vector3.Distance(transform.position, targetPos);
        Vector3 topPos=centerPos;
        topPos.y += distance/2;
        transform.DOPath(new Vector3[] { transform.position, topPos, targetPos },
            duration, PathType.CatmullRom).SetEase(Ease.OutQuad)//先快后慢
            .OnComplete(() =>_state = SunState.Idle);
    }

    public void Fall(Vector2 targetPos, float duration)
    {
        _state = SunState.Moving;
        transform.DOMove(targetPos, duration).SetEase(Ease.OutQuad)
            .OnComplete(() => _state = SunState.Idle);
    }

    public void Collect(Camp camp)
    {
        if (_state != SunState.Idle) return;
        print("开始收集");
        _state = SunState.Collecting;

        Vector3 targetPos= camp == Camp.Player1 ? SunManager.Instance.textPos1:SunManager.Instance.textPos2;
        // 4. 让阳光移动到目标位置
        transform.DOMove(targetPos, moveDuration)
            .SetEase(Ease.OutQuad)//先快后慢
            .OnComplete(() => {
            SunManager.Instance.AddSunPoint( value, camp);
            Destroy(gameObject);
        });
    }
    
}
