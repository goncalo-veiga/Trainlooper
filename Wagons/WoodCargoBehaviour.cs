using UnityEngine;

public class WoodCargoBehaviour : WagonBehaviour
{
    const int WOOD_GAIN = 30;

    public WoodCargoBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
     
        GameManager.I.Add(ResourceType.Wood, WOOD_GAIN, changeMax: true); // bump max
        GameManager.I.Add(ResourceType.Wood, WOOD_GAIN);

        host.enabled = false;            // job done
    }
}