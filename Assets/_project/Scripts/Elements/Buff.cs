using UnityEngine;

public enum buffType
{
    DoublePoint,
    Shield
}
public class Buff : MonoBehaviour
{
    public buffType buffType;
    public float duration=7.5f;
}
