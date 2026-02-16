using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public SpriteRenderer loseUI1;
    public SpriteRenderer loseUI2;
    public TextMeshProUGUI pauseText;
    public static GameManager Instance { get; private set; }
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        pauseText.enabled = false;
    }

    private bool _isPausing = false;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseOrContinue();
        }
    }

    private void PauseOrContinue()
    {
        if (_isPausing)
        {
            Time.timeScale = 1;
            _isPausing = false;
            pauseText.enabled=false;
        }
        else
        {
            Time.timeScale = 0;
            _isPausing = true;
            pauseText.enabled=true;
        }
    }
    public void LoadGame()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void GameOver(EndGameType endGameType)
    {
        if (endGameType == EndGameType.Win)
        {
            loseUI2.enabled = true;
        }
        else if (endGameType == EndGameType.Lose)
        {
            loseUI1.enabled = true;
            // #if UNITY_EDITOR
            // UnityEditor.EditorApplication.isPlaying = false;
            // #else
            // Application.Quit();
            // #endif
        }

        Time.timeScale = 0;
    }
}