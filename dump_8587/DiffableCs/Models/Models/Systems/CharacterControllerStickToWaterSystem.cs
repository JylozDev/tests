namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "bodyIdModel", "characterControllerState", "capsuleColliderParams", "characterControllerWater", "waterConstraints"})]
public class CharacterControllerStickToWaterSystem : System<ValueTuple`6<PhysicsCharacterConfig, BodyIdModel, IPrimitiveModel`1<CharacterControllerStateDescription>, ICapsuleColliderParamsModel, CharacterControllerWaterModel, WaterConstraintsModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CharacterControllerStickToWaterSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

