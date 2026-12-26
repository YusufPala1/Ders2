using System;
using TMPro;
using UnityEngine;

public class PointUI : MonoBehaviour
{
    public static Action<int> OnPointChanged;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI pointTMP;
    private void OnEnable()
    {
        OnPointChanged = UpdatePointTMP;
    }
    private void OnDisable()
    {
        OnPointChanged = null;
    }
    public void ShowPointUI()
    {
        _canvasGroup.alpha = 1;
    }
    public void HidePointUI()
    {
        _canvasGroup.alpha = 0;
    }
    public void UpdatePointTMP(int Point)
    {
        pointTMP.text = "Point: " + Point;
    }
}
