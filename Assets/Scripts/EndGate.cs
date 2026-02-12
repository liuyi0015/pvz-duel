using System;
using UnityEngine;

public enum EndGameType
{
    Win,
    Lose,
}
public class EndGate : MonoBehaviour
{
    public EndGameType endGameType;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Zombie"))
        {
            print("Zombie hit the lose_gate!");
            GameManager.Instance.GameOver(endGameType);
        }
    }
}