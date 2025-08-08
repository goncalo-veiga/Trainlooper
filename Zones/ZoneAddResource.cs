using UnityEngine;
public class ZoneAddResource : MonoBehaviour, IZoneEffect
{
    public ResourceType resource;
    public int amount = 10;

    public void ApplyEffect()
    {
        //Debug.Log("Added " + resource + " amount " + amount );
        GameManager.I.Add(resource, amount);
    }
}