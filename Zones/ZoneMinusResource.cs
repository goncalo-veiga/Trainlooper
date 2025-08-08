using UnityEngine;

public class ZoneMinusResource : MonoBehaviour, IZoneEffect
{
    public ResourceType resource;
    public int amount = 5;

    public void ApplyEffect()
    {
        GameManager.I.Add(resource, -amount);
    }
}