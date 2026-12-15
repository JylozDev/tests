namespace Game.Battle.EntityModel.Player.Movement;

public class PlayerMovementIntentionDirectionUpdater : IUpdater
{
	private readonly PlayerMovementInputModel _movementInput; //Field offset: 0x10
	private readonly PlayerRotationInputModel _rotationInput; //Field offset: 0x18
	private readonly CharacterRotationModel _characterRotation; //Field offset: 0x20
	private readonly CharacterMovementIntentionDirectionModel _movementIntentionDirection; //Field offset: 0x28

	public PlayerMovementIntentionDirectionUpdater(PlayerMovementInputModel movementInput, PlayerRotationInputModel rotationInput, CharacterRotationModel characterRotation, CharacterMovementIntentionDirectionModel movementIntentionDirection) { }

	public override void Update() { }

}

