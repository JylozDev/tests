namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "bodyIdModel", "characterControllerState", "capsuleColliderParams", "characterControllerGroundModel", "groundConstraintsModel", "state", "groundedEvent", null})]
public class CharacterControllerStickToGroundSystem : System<ValueTuple`8<PhysicsCharacterConfig, BodyIdModel, IPrimitiveModel`1<CharacterControllerStateDescription>, ICapsuleColliderParamsModel, CharacterControllerGroundModel, GroundConstraintsModel, IBattleCharacterStateModel, ValueTuple`1<IEventModel>>>
{
	private readonly PhysicsSceneModel _scene; //Field offset: 0x38

	public CharacterControllerStickToGroundSystem(PhysicsSceneModel scene) { }

	protected virtual void Tick(ITick tick) { }

}

