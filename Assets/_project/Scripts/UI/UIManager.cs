using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameManager;
    [Header("<color=cyan>Out Game UI</color>")]
    public MainMenuUI mainMenuUI;
    [Header("<color=cyan>In Game UI</color>")]
    public PointUI pointUI;
    public ComboUI comboUI;
    public void GameStarted()
    {
        NonInGameUI();
    }
    public void LevelStarted()
    {
        InGameUI();
    }
    public void NonInGameUI()
    {
        mainMenuUI.ShowMainMenuUI();
        pointUI.HidePointUI();
        comboUI.HideComboUI();
    }
    public void InGameUI()
    {
        mainMenuUI.HideMainMenuUI();
        pointUI.ShowPointUI();
        comboUI.ShowComboUI();
    }

    public void PlayButtonPressed()
    {
        gameManager.RestartLevel();
    }
}
