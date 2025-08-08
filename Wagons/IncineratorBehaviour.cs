using UnityEngine;

public class IncineratorBehaviour : WagonBehaviour
{
    const float WOOD_PER_SEC = 3f;

    public IncineratorBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.wood.perSecond += WOOD_PER_SEC;
        GameManager.I.canBurn = true;

        host.enabled = false;
    }
}