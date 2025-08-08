using UnityEngine;
public class ZoneAlien : MonoBehaviour, IZoneEffect
{
    [Tooltip("Chance that nothing happens (0-1)")]
    [Range(0, 1)] public float skipChance = 0.7f;

    public void ApplyEffect()
    {
        if (Random.value < skipChance)
        {
            return;
        }
        GameManager.I.ActiveAliens();
        GameManager.I.alienAttack = true;
    }

}