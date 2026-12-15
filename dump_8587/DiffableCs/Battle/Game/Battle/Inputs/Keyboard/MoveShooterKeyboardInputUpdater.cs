namespace Game.Battle.Inputs.Keyboard;

public class MoveShooterKeyboardInputUpdater : IUpdater
{
	private readonly InputAction _moveAction; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PlayerRotationInputModel _playerRotationInputModel; //Field offset: 0x20
	private readonly PlayerMovementInputModel _playerMovementInputModel; //Field offset: 0x28

	public MoveShooterKeyboardInputUpdater(InputAction moveAction, BattleInputModel battleInputModel, PlayerMovementInputModel playerMovementInputModel, PlayerRotationInputModel playerRotationInputModel) { }

	public override void Update() { }

}

