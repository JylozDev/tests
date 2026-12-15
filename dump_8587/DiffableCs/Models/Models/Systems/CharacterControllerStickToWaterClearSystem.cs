namespace Models.Systems;

public class CharacterControllerStickToWaterClearSystem : System<WaterConstraintsModel>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerStickToWaterClearSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

