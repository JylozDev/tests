namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "transform", "lastPosition"})]
public class CharacterControllerStuckInFallingSystem : System<ValueTuple`3<CharacterControllerModel, ITransformModel, LastPositionModel>>
{
	private const float _eps = 0,01; //Field offset: 0x0

	public CharacterControllerStuckInFallingSystem() { }

	protected virtual void Tick(ITick tick) { }

}

