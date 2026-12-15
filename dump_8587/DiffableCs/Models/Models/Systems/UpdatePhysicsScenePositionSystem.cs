namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "transform", "replicatedTransformModel", "lastPositionModel", "characterControllerModel", "stateModel"})]
public class UpdatePhysicsScenePositionSystem : System<ValueTuple`7<Int32, PhysicsBodyId, ITransformModel, CharacterReplicatedTransformModel, LastPositionModel, CharacterControllerModel, IBattleCharacterStateModel>>
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38
	private readonly WorldTickData _worldTickData; //Field offset: 0x40

	public UpdatePhysicsScenePositionSystem(PhysicsSceneModel scene, WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

