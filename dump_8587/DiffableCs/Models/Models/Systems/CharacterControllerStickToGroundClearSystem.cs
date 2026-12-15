namespace Models.Systems;

public class CharacterControllerStickToGroundClearSystem : System<GroundConstraintsModel>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerStickToGroundClearSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

