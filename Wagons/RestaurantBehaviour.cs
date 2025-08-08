using UnityEngine;

public class RestaurantBehaviour : WagonBehaviour
{
    const float FOOD_PER_SEC = 1f;

    public RestaurantBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.food.perSecond += FOOD_PER_SEC;

        host.enabled = false;
    }
}