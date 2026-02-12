using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandItem : MonoBehaviour
{
    public ItemType itemType;
    
    void Update()
    {
        FollowInput();
    }

    private void FollowInput()
    {
        Vector3 targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        // 保持z轴不变
        targetPosition.z = transform.position.z;
        transform.position = targetPosition;
    }
    
}
