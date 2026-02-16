using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter : Plant
{
    public Transform shootPoint;
    public PeaBullet peaPrefab;
    public float shootInterval;
    float shootTimer=0;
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
        pb.GetComponent<CampComponent>().camp = GetComponent<CampComponent>().camp;
    }
}
