using UnityEngine;

public class FoodFarmBehaviour : WagonBehaviour
{
    const float FOODFARM_GAIN = 0.15f;

    public FoodFarmBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {
        GameManager.I.Add(ResourceType.Food, Mathf.RoundToInt(GameManager.I.water.current * FOODFARM_GAIN));
        GameManager.I.Add(ResourceType.Water, -Mathf.RoundToInt(GameManager.I.water.current * FOODFARM_GAIN));

        host.enabled = false;
    }
}