using UnityEngine;

public class ShovelCard : Card
{
    public override bool Use(Cell cell)
    {
        cell.RemovePlant(Camp.Player1);
        return base.Use(cell);
    }
}