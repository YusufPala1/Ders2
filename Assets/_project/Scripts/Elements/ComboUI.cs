using System;
using TMPro;
using UnityEngine;

public class ComboUI : MonoBehaviour
{
    public static Action<int> OnComboChanged;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _comboTMP;
    private void OnEnable()
    {
        OnComboChanged = UpdateComboUI;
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

    public void UpdateComboUI(int afterComboCounter)
    {
        if (afterComboCounter < 2) _comboTMP.alpha = 0;
        else
        {
            _comboTMP.alpha = 1;
            _comboTMP.text = "Combo x" + afterComboCounter.ToString();
        }
    }
}
