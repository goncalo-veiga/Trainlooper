using UnityEngine;

public class FoodCargoBehaviour : WagonBehaviour
{
    const int FOOD_GAIN = 30;

    public FoodCargoBehaviour(Wagon w) : base(w) { }

    public override void Tick(float dt)
    {

        GameManager.I.Add(ResourceType.Food, FOOD_GAIN, changeMax: true); // bump max
        GameManager.I.Add(ResourceType.Food, FOOD_GAIN);

        host.enabled = false;            // job done
    }
}