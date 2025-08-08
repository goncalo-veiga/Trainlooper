using UnityEngine;

public class HorseEngineBehaviour : WagonBehaviour
{
    const float SPEED_GAIN = 15f;

    public HorseEngineBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        Train.I.speedKmh += SPEED_GAIN;

        host.enabled = false;            // job done
    }
}