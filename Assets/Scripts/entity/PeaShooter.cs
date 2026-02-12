using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter : Plant
{
    public Transform shootPoint;
    public PeaBullet peaPrefab;
    public float shootInterval;
    float shootTimer=0;
    void Start()
    {
        if (CampUtil.BelongPlayer2(gameObject))
        {
            //镜像对称
            GetComponent<SpriteRenderer>().flipX = true;
            // GetComponentInChildren<Transform>().localPosition=new Vector3(-0.5f,1,0);
            
        }
    }
    void Update()
    {
        shootTimer += Time.deltaTime;
        if (shootTimer >= shootInterval)
        {
            shootTimer = 0;
            Shoot();
        }
    }

    private void Shoot()
    {
        PeaBullet pb =Instantiate(peaPrefab, shootPoint.position, Quaternion.identity);
        Camp camp0 = GetComponent<CampComponent>().camp;
        Camp camp1= pb.GetComponent<CampComponent>().camp;
        if (camp0 == Camp.Player1) camp1 = Camp.Unattackable1;
        else if (camp0 == Camp.Player2) camp1 = Camp.Unattackable2;
        pb.GetComponent<CampComponent>().camp = camp1;
    }
}
