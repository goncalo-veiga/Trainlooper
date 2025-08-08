using UnityEngine;

public class FireDptBehaviour : WagonBehaviour
{
    const int WATER_GAIN = 30;

    public FireDptBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.Add(ResourceType.Water, WATER_GAIN, changeMax: true);
        GameManager.I.Add(ResourceType.Water, WATER_GAIN);
        GameManager.I.canFirefight = true;
        host.enabled = false;
    }
}