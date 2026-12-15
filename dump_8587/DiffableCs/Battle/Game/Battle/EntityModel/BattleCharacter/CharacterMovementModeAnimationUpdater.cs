namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterMovementModeAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x18
	private readonly CharacterRelativeVelocityModel _relativeVelocityModel; //Field offset: 0x20
	private readonly BattleCharacterConfig _battleCharacterConfig; //Field offset: 0x28
	private readonly IPrimitiveModel<Boolean> _isSprintingModel; //Field offset: 0x30
	private readonly ArmedModel _armedModel; //Field offset: 0x38
	private Vector2 _moveMode; //Field offset: 0x40
	private float _sprint; //Field offset: 0x48

	public CharacterMovementModeAnimationUpdater(CharacterAnimationView animationView, CharacterCrouchModel crouchModel, CharacterRelativeVelocityModel relativeVelocityModel, BattleCharacterConfig battleCharacterConfig, IPrimitiveModel<Boolean> isSprintingModel, ArmedModel armedModel) { }

	public override void Update() { }

}

