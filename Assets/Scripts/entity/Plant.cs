using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class Plant : MonoBehaviour
{
    private BloodComponent _bloodC;

    protected virtual void Start()
    {
        _bloodC = GetComponent<BloodComponent>();
        _bloodC.OnHealthChanged += AfterHealthChanged;
        if (CampUtil.IsOwner(gameObject,Camp.Player2))
        {
            transform.localScale = new Vector3(-1, 1, 1);//翻转
        }
    }
    private void AfterHealthChanged(int health)
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
