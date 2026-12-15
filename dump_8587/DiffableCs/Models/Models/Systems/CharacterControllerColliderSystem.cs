namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "crouchModel", "knockoutModel"})]
public class CharacterControllerColliderSystem : System<ValueTuple`3<CharacterControllerModel, CrouchModel, KnockoutModel>>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerColliderSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

