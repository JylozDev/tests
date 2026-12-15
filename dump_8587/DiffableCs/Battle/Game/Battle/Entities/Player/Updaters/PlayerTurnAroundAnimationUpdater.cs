namespace Game.Battle.Entities.Player.Updaters;

public class PlayerTurnAroundAnimationUpdater : IUpdater
{
	private readonly CharacterRelativeVelocityModel _relativeVelocity; //Field offset: 0x10
	private readonly CharacterMovementIntentionDirectionModel _movementIntentionDirection; //Field offset: 0x18
	private readonly CharacterAnimationView _characterAnimationView; //Field offset: 0x20
	private readonly BattleCharacterModel _character; //Field offset: 0x28
	private readonly InputModel _sprintInput; //Field offset: 0x30
	private readonly InputIntentionModel _sprintIntention; //Field offset: 0x38
	private readonly PlayerMovementInputModel _movementInput; //Field offset: 0x40
	private bool _turnHandled; //Field offset: 0x48
	private bool _isSprintTurning; //Field offset: 0x49
	private float _sprintTurnTime; //Field offset: 0x4C
	private float _sprintTurnWeight; //Field offset: 0x50

	public PlayerTurnAroundAnimationUpdater(CharacterRelativeVelocityModel relativeVelocity, CharacterMovementIntentionDirectionModel movementIntentionDirection, CharacterAnimationView characterAnimationView, BattleCharacterModel character, InputModel sprintInput, InputIntentionModel sprintIntention, PlayerMovementInputModel movementInput) { }

	private bool CanUseSprintTurn() { }

	private void ResetSprintTurn() { }

	public override void Update() { }

	private void UpdateSprintTurn(float dot, float sprintWeight) { }

}

