namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class PlayerRotationYawUpdater : IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private const float _affixTotalDuration = 0,2; //Field offset: 0x0
	private const float _sprintRotationSpeed = 8; //Field offset: 0x0
	private const float _easingSpeed = 13; //Field offset: 0x0
	private readonly BattleStanceModel _battleStanceModel; //Field offset: 0x10
	private readonly CharacterRotationModel _rotation; //Field offset: 0x18
	private readonly PlayerTurningModel _turning; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly BattleCharacterConfig _characterConfig; //Field offset: 0x30
	private readonly PlayerMovementInputModel _movementInputModel; //Field offset: 0x38
	private readonly CharacterVelocityModel _characterVelocityModel; //Field offset: 0x40
	private readonly ArmedModel _armedModel; //Field offset: 0x48
	private readonly DesiredYawModel _desiredYawModel; //Field offset: 0x50
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x58
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x60
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x68
	private readonly CharacterValidationModel _characterValidationModel; //Field offset: 0x70
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x78
	private readonly ITransformModel _transformModel; //Field offset: 0x80
	private readonly YawTowardsWorldObjectsModel _yawTowardsWorldObjects; //Field offset: 0x88
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x90
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x98
	private readonly IPrimitiveModel<Boolean> _isSprinting; //Field offset: 0xA0
	private readonly AutoLootAfterBreakColliderModel _autoLootAfterBreak; //Field offset: 0xA8
	private readonly CommonProlongedInteractionHandlersModel _prolongedInteractionHandlers; //Field offset: 0xB0
	private bool _wasStanding; //Field offset: 0xB8
	private float _affixTimeLeft; //Field offset: 0xBC
	private float _affixAngle; //Field offset: 0xC0
	private bool _threwWhileAirborne; //Field offset: 0xC4

	public PlayerRotationYawUpdater(BattleCharacterModel battleCharacterModel, CharacterRotationModel rotation, PlayerTurningModel turning, AutoLootAfterBreakColliderModel autoLootAfterBreak, INow now, DesiredYawModel desiredYawModel, BattleModel battleModel) { }

	private void BeginTransitionToMovement() { }

	private float EvaluateIntermediateRotationAffix() { }

	private float GetBattleStanceYaw(bool isStanding, bool isInputZero) { }

	private float GetCharactersYawTowardsObject(float objectX, float objectZ) { }

	private float GetUnarmedYaw() { }

	private float GetYaw(bool isStanding, bool isInputZero) { }

	private bool IsMoveInputBlocked() { }

	private bool TryGetYawTowardsBreakObjectChainedWithLoot(out float yaw) { }

	public override void Update() { }

	private void UpdateDesiredYaw() { }

}

