using UnityEngine;

public class ZoneStation : MonoBehaviour, IZoneEffect
{
    public void ApplyEffect() => StationUI.I.Open();
}