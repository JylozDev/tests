namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"armedModel", "shotEvent", "fireModel", "aimingModel", "aimStateModel", "prolongedInteractionModel"})]
public class StartArmedSystem : System<ValueTuple`6<ArmedModel, IEventModel, FireModel, AimingModel, AimStateModel, ProlongedInteractionModel>>
{

	public StartArmedSystem() { }

	protected virtual void Tick(ITick tick) { }

}

