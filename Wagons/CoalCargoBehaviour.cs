using UnityEngine;

public class CoalCargoBehaviour : WagonBehaviour
{
    const int COAL_GAIN = 15;

    public CoalCargoBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.Add(ResourceType.Coal, COAL_GAIN, changeMax: true); // bump max
        GameManager.I.Add(ResourceType.Coal, COAL_GAIN);

        host.enabled = false;            // job done
    }
}