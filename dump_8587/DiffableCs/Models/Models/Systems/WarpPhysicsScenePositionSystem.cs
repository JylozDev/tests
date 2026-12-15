namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transform", "character"})]
public class WarpPhysicsScenePositionSystem : System<ValueTuple`3<PhysicsBodyId, ITransformModel, CharacterControllerModel>>
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly PhysicsSceneModel _sceneModel; //Field offset: 0x38

	public WarpPhysicsScenePositionSystem(PhysicsSceneModel sceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

