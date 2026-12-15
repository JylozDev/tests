namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterRotationViewUpdater : IUpdater
{
	private readonly CharacterMovementView _movementView; //Field offset: 0x10
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20

	public CharacterRotationViewUpdater(CharacterMovementView view, CharacterRotationModel rotationModel, IBattleCharacterStateModel stateModel) { }

	public override void Update() { }

}

