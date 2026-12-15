namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"velocityModel", "stateModel"})]
public class CharacterInsideVehicleUpdateVelocitySystem : System<ValueTuple`2<CharacterVelocityModel, IBattleCharacterStateModel>>
{
	private const float _eps = 1E-05; //Field offset: 0x0

	public CharacterInsideVehicleUpdateVelocitySystem() { }

	protected virtual void Tick(ITick tick) { }

}

