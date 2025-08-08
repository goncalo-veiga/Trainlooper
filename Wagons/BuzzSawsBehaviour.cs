using UnityEngine;

public class BuzzSawsBehaviour : WagonBehaviour
{
    const int WOOD_GAIN = 15;

    public BuzzSawsBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.canBuzzSaw = true;
        GameManager.I.Add(ResourceType.Wood, WOOD_GAIN, changeMax: true);
        GameManager.I.Add(ResourceType.Wood, WOOD_GAIN);

        host.enabled = false;
    }
}