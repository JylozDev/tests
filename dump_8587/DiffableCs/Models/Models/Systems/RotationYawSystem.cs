namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "velocityModel", "isSprintingModel", "transformModel", "replicatedTransformModel", "lookDirectionModel", "stateModel", "turningModel", "characterDescription", "battleStanceModel", "moveInputModel", "desiredYawModel", "knockdown", "knockout", "characterValidation", "yawTowardsWorldObjectsModel", "itemActionProcess", null, null, null, null, null, null, null, null, null, null, null, null, null})]
public class RotationYawSystem : System<ValueTuple`8<CharacterControllerModel, CharacterVelocityModel, IPrimitiveModel`1<Boolean>, ITransformModel, CharacterReplicatedTransformModel, LookDirectionModel, IBattleCharacterStateModel, ValueTuple`8<TurningModel, BattleCharacterConfig, BattleStanceModel, VectorInputModel, DesiredYawModel, KnockdownModel, KnockoutModel, ValueTuple`3<CharacterValidationModel, YawTowardsWorldObjectsModel, ItemActionProcessModel>>>>
{
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly CommonProlongedInteractionHandlersModel _prolongedInteractionHandlers; //Field offset: 0x40

	public RotationYawSystem(WorldEntitiesModel worldEntitiesModel, CommonProlongedInteractionHandlersModel prolongedInteractionHandlers) { }

	private float GetBattleStanceYaw(TurningModel turningModel, ITransformModel transformModel, LookDirectionModel lookDirectionModel, BattleStanceModel battleStance, bool isStanding, long now, BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription) { }

	private float GetDesiredYaw(BattleStanceModel battleStance, CharacterControllerStateDescription characterState, Vector2 characterMoveInput, LookDirectionModel lookDirection, ITransformModel transform, VectorInputModel moveInput, KnockdownModel knockdown, bool isSprinting, DesiredYawModel desiredYaw, KnockoutModel knockout, CharacterValidationModel characterValidation, IBattleCharacterStateModel state, long now, YawTowardsWorldObjectsModel yawTowardsWorldObjectsModel, ItemActionProcessModel itemActionModel, BattleCharacterConfig characterConfig) { }

	private float GetKnockedYaw(ITransformModel transformModel, DesiredYawModel desiredYawModel, PhysicsCharacterConfig physicsConfig, float deltaTime) { }

	private float GetUnarmedYaw(DesiredYawModel desiredYawModel) { }

	private float GetYaw(ITransformModel transformModel, LookDirectionModel lookDirectionModel, bool isStanding, TurningModel turningModel, long now, BattleCharacterConfig characterConfig, BattleStanceModel battleStance, DesiredYawModel desiredYawModel, float deltaTime, IBattleCharacterStateModel stateModel, ItemActionProcessModel itemActionProcess) { }

	private bool IsMoveInputBlocked(KnockoutModel knockout, CharacterValidationModel characterValidation, IBattleCharacterStateModel state, KnockdownModel knockdown, long now) { }

	protected virtual void Tick(ITick tick) { }

}

