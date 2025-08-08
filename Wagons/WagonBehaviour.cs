using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WagonBehaviour
{
    protected Wagon host;
    protected GameObject self => host.gameObject;

    protected WagonBehaviour(Wagon w) => host = w;
    public virtual void Tick(float dt) { }
}
