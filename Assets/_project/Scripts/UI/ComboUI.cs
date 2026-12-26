using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComboUI : MonoBehaviour
{
    public static Action<int> OnComboChanged;
    public UIManager uiManager;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _comboTMP;
    [SerializeField] private Slider _comboTimerSlider;

    private bool isCActive;

    private void OnEnable()
    {
        OnComboChanged = UpdateComboTMP;
        OnComboChanged += SetSlider;
        _comboTMP.alpha = 0;
    }
    private void OnDisable()
    {
        OnComboChanged = null;
    }
    public void ShowComboUI()
    {
        _canvasGroup.alpha = 1;
    }
    public void HideComboUI()
    {
        _canvasGroup.alpha = 0;
    }
    public void UpdateComboTMP(int afterComboCounter)
    {
        if (afterComboCounter <2 ) 
        {
            if (uiManager.gameManager.player.isComboActive)
            {
                _comboTMP.DOKill();
                _comboTMP.DOColor(Color.red, 0.1f).OnComplete(() => DOVirtual.DelayedCall(0.3f, () => _comboTMP.alpha = 0f));
            }
            else
            {
                _comboTMP.alpha = 0;
            }
        }
        else
        {
            _comboTMP.DOKill();
            _comboTMP.color = Color.white;
            _comboTMP.alpha = 1;
            _comboTMP.text = "Combo x" + afterComboCounter.ToString();
        }
    }

    public void UpdateCTSlider(float ComboTimer, int afterComboCounter)
    {
        Image fillImage = _comboTimerSlider.fillRect.GetComponent<Image>();
        Color color = Color.green;
        if (ComboTimer <= 0.9f)
        {
            fillImage.DOColor(Color.red,0.17f);
        }
        else
        {
            fillImage.color = color;
        }
        
        _comboTimerSlider.value = ComboTimer;
    }

    private void SetSlider(int afterComboCounter)
    {
        _comboTimerSlider.maxValue = uiManager.gameManager.player.comboTimerInitVal;
        _comboTimerSlider.minValue = 0.0f;
        Image fillImage = _comboTimerSlider.fillRect.GetComponent<Image>();
        Color color = fillImage.color;
        fillImage.DOKill();

        if (afterComboCounter >= 2) color.a = 1f;
        else color.a = 0f;

        fillImage.color = color;
    }
}
