namespace Game.Battle.Inputs;

public class MoveShooterTouchInputUpdater : IUpdater
{
	private readonly MoveDpadView _moveDpadView; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PlayerMovementInputModel _playerMovementInputModel; //Field offset: 0x20
	private readonly PlayerRotationInputModel _playerRotationInputModel; //Field offset: 0x28

	public MoveShooterTouchInputUpdater(MoveDpadView moveDpadView, BattleInputModel battleInputModel, PlayerMovementInputModel playerMovementInputModel, PlayerRotationInputModel playerRotationInputModel) { }

	public override void Update() { }

}

