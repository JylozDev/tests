namespace Game.Battle.Inputs.Updaters.Touch;

public class MoveCarCityTouchInputUpdater : IUpdater
{
	private readonly CarControlView _carControlView; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PlayerMovementInputModel _movementInputModel; //Field offset: 0x20

	public MoveCarCityTouchInputUpdater(CarControlView carControlView, BattleInputModel battleInputModel, PlayerMovementInputModel movementInputModel) { }

	public override void Update() { }

}

