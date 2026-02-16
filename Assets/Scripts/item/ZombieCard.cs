using System;
using UnityEngine;

public class ZombieCard : Card
{
    public Zombie zombiePrefab;
    public override bool Use(Cell cell)
    {
        cell.SummonZombie(zombiePrefab,camp);
        return base.Use(cell);
    }
}