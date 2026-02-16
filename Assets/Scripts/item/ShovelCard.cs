using UnityEngine;

public class ShovelCard : Card
{
    public override bool Use(Cell cell)
    {
        cell.RemovePlant(camp);
        return base.Use(cell);
    }
}