namespace Models.Systems;

public class CharacterControllerApplyVelocitySystem : System<CharacterControllerModel>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerApplyVelocitySystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

