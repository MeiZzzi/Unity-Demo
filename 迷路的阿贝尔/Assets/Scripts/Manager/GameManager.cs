using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private bool isGamePlaying;
    public bool IsGamePlaying { get => isGamePlaying; }

    private GameManager()
    {
        Init();
    }
    private void Init()
    {
        Time.timeScale = 1;
        isGamePlaying = true;
    }

    public void PauseGame()
    {
        PlayerInputManager.Instance.DisableInput();
        Time.timeScale = 0;
        isGamePlaying = false;
    }
    public void ResumeGame()
    {
        PlayerInputManager.Instance.EnableInput();
        Time.timeScale = 1;
        isGamePlaying = true;
    }
}