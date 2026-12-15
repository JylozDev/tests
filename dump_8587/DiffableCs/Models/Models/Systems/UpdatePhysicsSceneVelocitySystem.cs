namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"transformModel", "lastPositionModel", "velocityModel", "stateModel"})]
public class UpdatePhysicsSceneVelocitySystem : System<ValueTuple`4<ITransformModel, LastPositionModel, CharacterVelocityModel, IBattleCharacterStateModel>>
{
	private const float _eps = 1E-05; //Field offset: 0x0

	public UpdatePhysicsSceneVelocitySystem() { }

	protected virtual void Tick(ITick tick) { }

}

