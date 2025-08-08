using System.Collections.Generic;

public static class WagonBehaviourFactory
{
    static readonly Dictionary<WagonType, System.Func<Wagon, WagonBehaviour>> map =
        new()
        {
            { WagonType.Passenger,  w => new PassengerBehaviour(w) },
            { WagonType.CoalCargo,w => new CoalCargoBehaviour(w) },
            { WagonType.WoodCargo,w => new WoodCargoBehaviour(w) },
            { WagonType.FoodCargo,w => new FoodCargoBehaviour(w) },
            { WagonType.WaterTank,w => new WaterTankBehaviour(w) },
            { WagonType.Incinerator,w => new IncineratorBehaviour(w) },
            { WagonType.HorseEngine,w => new HorseEngineBehaviour(w) },
            { WagonType.Buzzsaws,w => new BuzzSawsBehaviour(w) },
            { WagonType.FoodFarm,w => new FoodFarmBehaviour(w) },
            { WagonType.Restaurant,w => new RestaurantBehaviour(w) },
            { WagonType.FireDpt,w => new FireDptBehaviour(w) },

        };

    public static WagonBehaviour Create(WagonType type, Wagon wagon)
        => map.TryGetValue(type, out var ctor) ? ctor(wagon) : null;
}