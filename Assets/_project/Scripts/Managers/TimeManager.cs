using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float gameTime;
    void Update()
    {
        gameTime += Time.deltaTime;
    }
}
