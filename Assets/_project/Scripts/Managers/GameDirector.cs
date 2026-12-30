using System;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public TimeManager timeManager;
    public UIManager uiManager;
    public BuffManager buffManager;
    public Spawner spawner;
    public Player player;
    private void Start()
    {
        player.gameObject.SetActive(false);
        uiManager.GameStarted();
    }

    public void RestartLevel()
    {
        player.gameObject.SetActive(true);
        spawner.StartSpawners();
        uiManager.LevelStarted();
    }
}
