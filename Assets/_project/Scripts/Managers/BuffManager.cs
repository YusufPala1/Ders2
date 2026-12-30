using System;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static event Action<buffType, float> OnBuffStarted;
    public static event Action<buffType> OnBuffEnded;
    private readonly Dictionary<buffType, float> _activeBuffs = new Dictionary<buffType, float>();
    private readonly List<buffType> _keysBuffer = new List<buffType>();

    private void Update()
    {
        if (_activeBuffs.Count == 0) return;
        _keysBuffer.Clear();
        _keysBuffer.AddRange(_activeBuffs.Keys);
        for(int i = 0; i < _keysBuffer.Count; i++)
        {
            buffType type = _keysBuffer[i];
            _activeBuffs[type] -= Time.deltaTime;
            if (_activeBuffs[type] <= 0f)
            {
                _activeBuffs.Remove(type);
                OnBuffEnded?.Invoke(type);
            }
        }
    }
    public void ActivateBuff(buffType type,float duration)
    {
        if (_activeBuffs.ContainsKey(type))
        {
            _activeBuffs[type] = duration;
        }
        else
        {
            _activeBuffs.Add(type, duration);
        }
        Debug.Log(type.ToString()+" ACTIVATED");
        OnBuffStarted?.Invoke(type, duration);
    }
    public bool isBuffActive(buffType type)
    {
        return _activeBuffs.ContainsKey(type);  
    }
    public float GetRemainingTime(buffType type)
    {
        return _activeBuffs.TryGetValue(type, out float remainingDuration) ? remainingDuration : 0f;
    }
    public void ClearAllBuffs()
    {
        _activeBuffs.Clear();
    }
}
