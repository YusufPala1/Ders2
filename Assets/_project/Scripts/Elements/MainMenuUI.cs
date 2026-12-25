using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public UIManager uiManager;
    [SerializeField]private CanvasGroup _canvasGroup;
    [SerializeField]private Button _playButton;

    public void ShowMainMenuUI()
    {
        _canvasGroup.alpha = 1;
        _playButton.interactable = true;
        _canvasGroup.blocksRaycasts = true;

    }

    public void HideMainMenuUI()
    {
        _canvasGroup.alpha = 0;
        _playButton.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }
    public void PlayButtonPressed()
    {
        uiManager.PlayButtonPressed();
    }
}
