using UnityEngine;

public class Wagon : MonoBehaviour
{
    public WagonType type;                       // enum
    public WagonBehaviour behaviour;             // runtime behaviour

    void Awake()
    {
        behaviour = WagonBehaviourFactory.Create(type, this);
    }

    void Update()
    {
        behaviour?.Tick(Time.deltaTime);
    }
}