using UnityEngine;

public class WaterTankBehaviour : WagonBehaviour
{
    const int WATER_GAIN = 25;

    public WaterTankBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        // one-time on spawn
        GameManager.I.Add(ResourceType.Water, WATER_GAIN, changeMax: true); // bump max
        GameManager.I.Add(ResourceType.Water, WATER_GAIN);

        host.enabled = false;            // job done
    }
}