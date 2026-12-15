namespace Game.Battle.Inputs.Updaters.Keyboard;

public class MoveVehicleCityKeyboardInputUpdater : IUpdater
{
	private readonly InputAction _moveAction; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PlayerMovementInputModel _movementInputModel; //Field offset: 0x20

	public MoveVehicleCityKeyboardInputUpdater(InputAction moveAction, BattleInputModel battleInputModel, PlayerMovementInputModel movementInputModel) { }

	public override void Update() { }

}

