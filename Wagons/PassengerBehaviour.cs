using UnityEngine;

public class PassengerBehaviour : WagonBehaviour
{
    const int PASSENGERS_GAIN = 3;

    public PassengerBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        // one-time on spawn
        GameManager.I.Add(ResourceType.Passengers, PASSENGERS_GAIN, changeMax: true); // bump max
        GameManager.I.Add(ResourceType.Passengers, PASSENGERS_GAIN);
        
        host.enabled = false;            // job done
    }
}