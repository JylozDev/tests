namespace Models.Systems;

public class CharacterControllerForwardMovementClearSystem : System<CharacterControllerModel>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerForwardMovementClearSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

