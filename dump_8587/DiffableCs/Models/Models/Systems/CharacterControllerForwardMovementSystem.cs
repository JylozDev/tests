namespace Models.Systems;

public class CharacterControllerForwardMovementSystem : System<CharacterControllerModel>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerForwardMovementSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

