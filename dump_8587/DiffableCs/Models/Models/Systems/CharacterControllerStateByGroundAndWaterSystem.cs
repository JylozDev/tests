namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "groundedEvent", "swimmingStartEvent", "timeFalling"})]
public class CharacterControllerStateByGroundAndWaterSystem : System<ValueTuple`4<CharacterControllerModel, IEventModel, IEventModel, IPrimitiveModel`1<Int64>>>
{

	public CharacterControllerStateByGroundAndWaterSystem() { }

	private CharacterControllerStateDescription GetNewState(CharacterControllerModel character) { }

	protected virtual void Tick(ITick tick) { }

}

