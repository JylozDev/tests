namespace ClientCore.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "characterControllerState", "characterControllerGround", "characterControllerWater", "capsuleColliderParams", "physicsCharacterDescription"})]
public class CharacterControllerPhysicsPredictionSystem : System<ValueTuple`6<PhysicsBodyId, IPrimitiveModel`1<CharacterControllerStateDescription>, CharacterControllerGroundModel, CharacterControllerWaterModel, ICapsuleColliderParamsModel, PhysicsCharacterConfig>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CharacterControllerPhysicsPredictionSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

