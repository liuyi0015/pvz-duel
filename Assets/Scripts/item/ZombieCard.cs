using System;
using UnityEngine;

public class ZombieCard : Card
{
    public Zombie zombiePrefab;
    public override bool Use(Cell cell)
    {
        cell.SummonZombie(zombiePrefab, Camp.Player1);
        return base.Use(cell);
    }
}